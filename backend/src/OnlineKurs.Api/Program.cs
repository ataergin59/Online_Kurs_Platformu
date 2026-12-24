using System.Text.Json.Serialization;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using OnlineKurs.Api.Data;
using OnlineKurs.Api.Filters;
using OnlineKurs.Api.Options;
using OnlineKurs.Api.Services;
using OnlineKurs.Api.Swagger;

var builder = WebApplication.CreateBuilder(args);

// ---------- Veritabanı ----------
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException(
        "ConnectionStrings:DefaultConnection tanımlı değil. appsettings.Development.json veya ortam değişkeni ile verin.");

builder.Services.AddDbContext<AppDbContext>(opt => opt.UseNpgsql(PostgresConnectionString.Normalize(connectionString)));

// ---------- Kimlik doğrulama (JWT) ----------
var jwtSection = builder.Configuration.GetSection(JwtOptions.SectionName);
builder.Services.Configure<JwtOptions>(jwtSection);
var jwt = jwtSection.Get<JwtOptions>() ?? new JwtOptions();
if (string.IsNullOrWhiteSpace(jwt.Key) || jwt.Key.Length < 32)
    throw new InvalidOperationException("Jwt:Key en az 32 karakter olmalıdır (appsettings.Development.json veya ortam değişkeni).");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddScoped<IPasswordHasher, BcryptPasswordHasher>();
builder.Services.AddScoped<ITokenService, JwtTokenService>();
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<ILoginThrottle, LoginThrottle>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();
builder.Services.AddScoped<ICourseAccess, CourseAccessService>();
builder.Services.AddScoped<IProgressService, ProgressService>();

// ---------- API + Swagger ----------
builder.Services.AddControllers(o => o.Filters.Add<RejectNullCharacterFilter>())
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Online Kurs Platformu API",
        Version = "v1",
        Description = """
            Eğitmenlerin kurs ve bölüm yayınladığı, öğrencilerin kurslara kayıt olduğu e-öğrenme platformunun REST API'si.

            **Nasıl denenir?**
            1. `POST /api/auth/login` ile giriş yapın (örnek: `ayse@onlinekurs.com` / seed şifresi).
            2. Dönen `token` değerini sağ üstteki **Authorize** düğmesine yapıştırın.
            3. Kilit simgeli uç noktaları artık çağırabilirsiniz.

            **Roller:** `Admin` (her şeyi yönetir), `Instructor` (kendi kurslarını yönetir), `Student` (kurslara kayıt olur).

            **Durum kodları:** 200 OK · 201 Created · 204 No Content · 400 doğrulama hatası · 401 giriş gerekli ·
            403 yetki yok · 404 bulunamadı · 409 çakışma · 429 çok fazla deneme. Hatalar RFC 9110 `ProblemDetails` biçiminde döner.
            """
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Giriş yaptıktan sonra dönen JWT değerini yapıştırın (\"Bearer\" yazmadan)."
    });
    c.OperationFilter<AuthorizeOperationFilter>();
    c.DocumentFilter<TagOrderDocumentFilter>();

    // Uç nokta ve DTO XML açıklamaları (summary, remarks, example) dokümana eklenir; etiket açıklamaları TagOrderDocumentFilter içindedir.
    var xmlPath = Path.Combine(AppContext.BaseDirectory, $"{typeof(Program).Assembly.GetName().Name}.xml");
    if (File.Exists(xmlPath)) c.IncludeXmlComments(xmlPath);
});

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<UniqueViolationHandler>();

// React uygulamasının farklı bir adresten API'ye erişebilmesi için CORS.
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .WithOrigins(allowedOrigins)
    .AllowAnyHeader()
    .AllowAnyMethod()));

var app = builder.Build();

// Beklenmeyen hatalarda yığın izi yerine standart ProblemDetails (500) döner.
app.UseExceptionHandler();
app.UseStatusCodePages();

// Canlı API dokümantasyonu: /swagger (Swagger:Enabled=false ile kapatılabilir).
if (app.Configuration.GetValue("Swagger:Enabled", true))
{
    app.UseSwagger();
    app.UseSwaggerUI(ui =>
    {
        ui.SwaggerEndpoint("/swagger/v1/swagger.json", "Online Kurs API v1");
        ui.DocumentTitle = "Online Kurs Platformu API Dokümantasyonu";
        ui.EnablePersistAuthorization();
        ui.DisplayRequestDuration();
        ui.EnableTryItOutByDefault();
        ui.DefaultModelsExpandDepth(0);
    });
    app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
}

if (app.Configuration.GetValue<bool>("Seed:Enabled"))
    await DataSeeder.SeedAsync(app.Services, app.Configuration, app.Logger);

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }
