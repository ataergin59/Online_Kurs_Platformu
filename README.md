# Online Kurs (E-Öğrenme) Platformu

BMB315 dönem projesi — **1230606072 Süleyman Ata Ergin**

Eğitmenlerin kurs ve kurs bölümleri (dersler) oluşturabildiği, öğrencilerin kurslara kayıt olabildiği bir e-öğrenme platformu.

## Kullanılan Teknolojiler

| Katman | Teknoloji |
| --- | --- |
| Ön yüz | React (Vite) |
| API | ASP.NET Core 8 Web API |
| ORM | Entity Framework Core 8 |
| Veritabanı | PostgreSQL 16 |
| Kimlik doğrulama | JWT + BCrypt |
| API dokümantasyonu | OpenAPI / Swagger (Swashbuckle) |
| Test | xUnit |

## Ana Varlıklar

- **Kullanıcı** (Admin / Eğitmen / Öğrenci rolleri)
- **Eğitmen** (kullanıcıya bağlı eğitmen profili)
- **Kurs**
- **Bölüm (Ders)**
- **Kayıt** (öğrenci ↔ kurs)

## Geliştirme Ortamı (taslak)

1. PostgreSQL'i başlatın: `.env.example` dosyasını `.env` olarak kopyalayıp şifreyi girin, ardından `docker compose up -d`.
2. `backend/src/OnlineKurs.Api/appsettings.Development.example.json` dosyasını `appsettings.Development.json` olarak kopyalayıp bağlantı cümlesini ve JWT anahtarını doldurun.
3. Veritabanını oluşturun:
   ```bash
   cd backend
   dotnet tool restore
   dotnet ef database update -p src/OnlineKurs.Api
   ```
4. API'yi çalıştırın: `dotnet run --project src/OnlineKurs.Api` → Swagger: http://localhost:5096/swagger

Testleri çalıştırmak için: `cd backend && dotnet test`

Veritabanı şeması: `database/schema.sql` (EF Core migration'larından üretilmiştir).

## Örnek Kullanıcılar

Geliştirme ortamında (`Seed:Enabled = true`) API ilk açılışta migration'ları uygular ve veritabanı boşsa örnek verileri yükler.
Tüm örnek hesapların şifresi `appsettings.Development.json` içindeki `Seed:DefaultPassword` değeridir (örnek dosyada `Demo1234!`).

| Rol | Ad Soyad | E-posta |
| --- | --- | --- |
| Admin | Sistem Yöneticisi | admin@onlinekurs.com |
| Eğitmen | Ayşe Yılmaz | ayse@onlinekurs.com |
| Eğitmen | Mehmet Kaya | mehmet@onlinekurs.com |
| Eğitmen | Zeynep Demir | zeynep@onlinekurs.com |
| Öğrenci | Ali Öztürk | ali@onlinekurs.com |
| Öğrenci | Elif Şahin | elif@onlinekurs.com |

> Ekran görüntüleri proje ilerledikçe eklenecektir.
