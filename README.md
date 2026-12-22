# Online Kurs (E-Öğrenme) Platformu

BMB315 dönem projesi — **1230606072 Süleyman Ata Ergin**

Eğitmenlerin kurs ve kurs bölümleri (dersler) yayınladığı, öğrencilerin kurslara kayıt olup ders içeriklerine eriştiği bir e-öğrenme platformu.
Proje bir **React** tek sayfa uygulaması, bir **ASP.NET Core Web API** ve bir **PostgreSQL** veritabanından oluşur.
Ek özellik olarak API'nin **OpenAPI (Swagger)** ile canlı dokümantasyonu sunulur.

![Kurs listesi](docs/screenshots/02-kurs-listesi.png)

## İçindekiler

- [Kullanılan Teknolojiler](#kullanılan-teknolojiler)
- [Özellikler](#özellikler)
- [Kurulum ve Çalıştırma](#kurulum-ve-çalıştırma)
- [Örnek Kullanıcılar](#örnek-kullanıcılar)
- [API Uç Noktaları](#api-uç-noktaları)
- [Veritabanı](#veritabanı)
- [Güvenlik](#güvenlik)
- [Testler](#testler)
- [Ekran Görüntüleri](#ekran-görüntüleri)
- [Proje Yapısı](#proje-yapısı)
- [Yapay Zekâ Aracı Kullanımı](#yapay-zekâ-aracı-kullanımı)

## Kullanılan Teknolojiler

| Katman | Teknoloji |
| --- | --- |
| Ön yüz | React 19, React Router 6, Vite, saf CSS (duyarlı tasarım) |
| API | ASP.NET Core 8 Web API (controller tabanlı) |
| ORM | Entity Framework Core 8 + Npgsql |
| Veritabanı | PostgreSQL 16 |
| Kimlik doğrulama | JWT (Bearer) + BCrypt şifre hash'leme |
| API dokümantasyonu | OpenAPI 3 / Swagger UI (Swashbuckle) |
| Test | xUnit, ASP.NET Core `WebApplicationFactory`, EF Core InMemory |

## Özellikler

**Roller ve yetkiler**

| Rol | Yapabildikleri |
| --- | --- |
| Ziyaretçi | Yayınlanmış kursları listeler, arar, filtreler, kurs detayını ve bölüm başlıklarını görür |
| Öğrenci (`Student`) | Kursa kayıt olur, kayıtlı olduğu kursların ders içeriklerini görür, ilerlemesini günceller, kaydını siler |
| Eğitmen (`Instructor`) | Kurs oluşturur; **yalnızca kendi** kurslarını düzenler/siler, bölüm ekler, kursa kayıtlı öğrencileri görür, profilini günceller |
| Yönetici (`Admin`) | Tüm kursları (taslaklar dahil) görür, düzenler, siler; herhangi bir eğitmen adına kurs açar |

**Ekranlar (ön yüz)**

| Ekran | Adres | Açıklama |
| --- | --- | --- |
| Giriş | `/giris` | E-posta + şifre ile giriş |
| Kayıt | `/kayit` | Öğrenci veya eğitmen hesabı oluşturma |
| Kurs listesi | `/` | Arama, kategori/seviye/fiyat filtresi, sıralama, sayfalama (filtreler adres çubuğunda tutulur) |
| Kurs detayı | `/kurs/:id` | Açıklama, bölümler, kursa kayıt, kayıtlıysa ders içerikleri |
| Kurs ekleme / düzenleme | `/kurs/yeni`, `/kurs/:id/duzenle` | Kurs bilgileri + bölüm ekleme/düzenleme/silme |
| Kurslarım | `/kurslarim` | Eğitmenin kursları (admin için tüm kurslar), öğrenci listesi ve ilerlemeleri |
| Kayıtlarım | `/kayitlarim` | Öğrencinin kursları, ilerleme güncelleme, kayıttan çıkma |

Arayüz semantik HTML5 (`header`, `nav`, `main`, `article`, `aside`, `section`, `footer`) ile yazılmıştır. Klavye ile kullanım ve ekran okuyucular için etiketler eklenmiştir. Tasarım 360 px telefondan masaüstüne kadar uyumludur: mobilde açılır menü kullanılır, tablolar kart görünümüne geçer.

## Kurulum ve Çalıştırma

### Gereksinimler

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 20+](https://nodejs.org/) ve npm
- PostgreSQL 16: yerel kurulum ya da Docker

### 1. Veritabanı

Docker ile:

```bash
cp .env.example .env        # .env içindeki POSTGRES_PASSWORD değerini değiştirin
docker compose up -d
```

Yerel PostgreSQL kullanıyorsanız `online_kurs` adında boş bir veritabanı oluşturmanız yeterlidir. Tablolar ilk çalıştırmada migration ile oluşturulur.

### 2. API (backend)

```bash
cd backend/src/OnlineKurs.Api
cp appsettings.Development.example.json appsettings.Development.json
```

`appsettings.Development.json` içinde şu değerleri doldurun:

- `ConnectionStrings:DefaultConnection`: PostgreSQL bağlantı cümlesi (şifre `.env` ile aynı olmalı)
- `Jwt:Key`: en az 32 karakterlik rastgele bir gizli anahtar
- `Seed:DefaultPassword`: örnek kullanıcıların şifresi

Ardından:

```bash
cd ../..                       # backend klasörü
dotnet tool restore            # dotnet-ef aracını yükler
dotnet run --project src/OnlineKurs.Api
```

- API: http://localhost:5096
- **Swagger (canlı API dokümantasyonu): http://localhost:5096/swagger**

Geliştirme ortamında (`Seed:Enabled = true`) API açılışta migration'ları kendisi uygular ve veritabanı boşsa örnek verileri yükler.
Migration'ları elle uygulamak için: `dotnet ef database update -p src/OnlineKurs.Api`.

> Gizli bilgiler (bağlantı şifresi, JWT anahtarı) yalnızca `appsettings.Development.json` ve `.env` dosyalarında tutulur. Bu dosyalar `.gitignore` ile depo dışında bırakılmıştır. Depoda yalnızca `*.example*` şablonları bulunur. Üretimde aynı değerler ortam değişkeniyle verilebilir (örn. `ConnectionStrings__DefaultConnection`, `Jwt__Key`).

### 3. Ön yüz (frontend)

```bash
cd frontend
npm install
npm run dev
```

Uygulama http://localhost:5173 adresinde açılır. Vite geliştirme sunucusu `/api` isteklerini `http://localhost:5096` adresindeki API'ye yönlendirir.
API farklı bir adresteyse `VITE_API_TARGET` ortam değişkeni ile değiştirilebilir. Üretim derlemesi için: `npm run build`.

## Örnek Kullanıcılar

Örnek verilerde 6 kullanıcı, 4 kategoride 9 kurs (biri taslak), bu kurslara ait 28 bölüm ve 6 kayıt bulunur.
Tüm örnek hesapların şifresi `Seed:DefaultPassword` değeridir. Örnek ayar dosyasında bu değer **`Demo1234!`** olarak verilmiştir.

| Rol | Ad Soyad | E-posta |
| --- | --- | --- |
| Admin | Sistem Yöneticisi | admin@onlinekurs.com |
| Eğitmen | Ayşe Yılmaz | ayse@onlinekurs.com |
| Eğitmen | Mehmet Kaya | mehmet@onlinekurs.com |
| Eğitmen | Zeynep Demir | zeynep@onlinekurs.com |
| Öğrenci | Ali Öztürk | ali@onlinekurs.com |
| Öğrenci | Elif Şahin | elif@onlinekurs.com |

## API Uç Noktaları

Uç noktaların tamamı Swagger arayüzünde örnek isteklerle denenebilir: önce `POST /api/auth/login` çağrılır, dönen token **Authorize** düğmesine yapıştırılır.

| Metot | Uç nokta | Yetki | Başarılı | Hata kodları |
| --- | --- | --- | --- | --- |
| POST | `/api/auth/register` | Herkes | 201 | 400, 409 |
| POST | `/api/auth/login` | Herkes | 200 | 400, 401 |
| GET | `/api/auth/me` | Giriş yapmış | 200 | 401 |
| GET | `/api/courses?search=&category=&level=&instructorId=&minPrice=&maxPrice=&sort=&page=&pageSize=` | Herkes | 200 | 400 |
| GET | `/api/courses/categories` | Herkes | 200 | |
| GET | `/api/courses/{id}` | Herkes | 200 | 404 |
| POST | `/api/courses` | Eğitmen, Admin | 201 | 400, 401, 403 |
| PUT | `/api/courses/{id}` | Kursun eğitmeni, Admin | 200 | 400, 401, 403, 404 |
| DELETE | `/api/courses/{id}` | Kursun eğitmeni, Admin | 204 | 401, 403, 404 |
| GET | `/api/courses/{courseId}/lessons` | Herkes | 200 | 404 |
| GET | `/api/courses/{courseId}/lessons/{id}` | Kayıtlı öğrenci, kursun eğitmeni, Admin | 200 | 401, 403, 404 |
| POST | `/api/courses/{courseId}/lessons` | Kursun eğitmeni, Admin | 201 | 400, 401, 403, 404 |
| PUT | `/api/courses/{courseId}/lessons/{id}` | Kursun eğitmeni, Admin | 200 | 400, 401, 403, 404 |
| DELETE | `/api/courses/{courseId}/lessons/{id}` | Kursun eğitmeni, Admin | 204 | 401, 403, 404 |
| POST | `/api/enrollments` | Öğrenci | 201 | 400, 401, 403, 404, 409 |
| GET | `/api/enrollments/me` | Öğrenci | 200 | 401, 403 |
| PATCH | `/api/enrollments/{id}/progress` | Kaydın sahibi öğrenci | 200 | 400, 401, 403, 404 |
| DELETE | `/api/enrollments/{id}` | Kaydın sahibi, Admin | 204 | 401, 403, 404 |
| GET | `/api/courses/{courseId}/students` | Kursun eğitmeni, Admin | 200 | 401, 403, 404 |
| GET | `/api/instructors?search=` | Herkes | 200 | 400 |
| GET | `/api/instructors/{id}` | Herkes | 200 | 404 |
| PUT | `/api/instructors/me` | Eğitmen | 200 | 400, 401, 403, 404 |

Hata cevapları RFC 9110 `ProblemDetails` biçimindedir. Doğrulama hatalarında `errors` alanı, alan bazında Türkçe mesajlar içerir.

## Veritabanı

Şema EF Core **migration** dosyalarıyla yönetilir (`backend/src/OnlineKurs.Api/Data/Migrations`).
Migration'lardan üretilmiş SQL betiği **`database/schema.sql`** dosyasındadır. Betiği yeniden üretmek için:

```bash
cd backend
dotnet ef migrations script -i -p src/OnlineKurs.Api -o ../database/schema.sql
```

```
users (Id, FullName, Email UNIQUE, PasswordHash, Role, CreatedAt)
  │ 1─1
  ├── instructors (Id, UserId FK→users UNIQUE, Title, Bio, Expertise)
  │       │ 1─N
  │       └── courses (Id, InstructorId FK→instructors, Title, Description, Category, Level, Price, IsPublished, CreatedAt, UpdatedAt)
  │               │ 1─N
  │               ├── lessons (Id, CourseId FK→courses, Title, Content, VideoUrl, DurationMinutes, OrderNo)
  │               │ 1─N
  └── 1─N ── enrollments (Id, UserId FK→users, CourseId FK→courses, EnrolledAt, ProgressPercent)
                 UNIQUE (UserId, CourseId), CHECK (ProgressPercent BETWEEN 0 AND 100)
```

- Kurs silinince bölümleri ve kayıtları da silinir (`ON DELETE CASCADE`).
- Kursu olan bir eğitmen profili silinemez (`ON DELETE RESTRICT`).

## Güvenlik

| Gereksinim | Uygulama |
| --- | --- |
| SQL Injection | Tüm sorgular EF Core (LINQ) ile parametreli çalışır. Ham SQL yoktur. Aramada LIKE joker karakterleri (`%`, `_`) kaçışlanır. |
| Şifreler | BCrypt (work factor 11) ile hash'lenir, düz metin hiçbir yerde saklanmaz. Giriş hatasında "kullanıcı yok" ile "şifre yanlış" ayırt edilmez. |
| Kimlik doğrulama / yetkilendirme | JWT. İmza, süre, issuer ve audience doğrulanır. `[Authorize(Roles = ...)]` ile rol kontrolü yapılır. Ayrıca sahiplik kontrolü vardır: eğitmen yalnızca kendi kursunu, öğrenci yalnızca kendi kaydını değiştirebilir (aksi hâlde 403). |
| Sunucu tarafı doğrulama | DataAnnotations (`Required`, `StringLength`, `Range`, `EmailAddress`, `RegularExpression`, `IValidatableObject`). Geçersiz istekler 400 döner. Video adresleri yalnızca `http/https` olabilir (`javascript:` engellenir). |
| XSS | React tüm içeriği metin olarak basar (otomatik HTML kodlama). Projede `dangerouslySetInnerHTML` kullanılmaz. Dış bağlantılar `rel="noopener noreferrer"` ile açılır. |
| Gizli bilgiler | `appsettings.Development.json` ve `.env` dosyalarındadır, depoya alınmaz. Uygulama, eksik veya kısa JWT anahtarıyla başlamaz. |
| Hata yönetimi | Beklenmeyen hatalarda yığın izi yerine standart 500 `ProblemDetails` döner. |
| CORS | Yalnızca yapılandırmada izin verilen ön yüz adresi (`Cors:AllowedOrigins`). |

## Testler

```bash
cd backend
dotnet test
```

**35 otomatik test** (xUnit) bulunur:

- **Birim testleri** (`tests/OnlineKurs.Tests/Unit`): BCrypt hash/doğrulama, JWT içeriği ve süresi, kayıt/kurs/bölüm girdi doğrulama kuralları, sayfalama hesabı.
- **Entegrasyon testleri** (`tests/OnlineKurs.Tests/Integration`): API, `WebApplicationFactory` ile bellekte ayağa kaldırılır ve gerçek HTTP istekleriyle test edilir. Veritabanı olarak EF Core InMemory kullanılır, PostgreSQL gerekmez. Kapsanan konular:
  - 201 / 400 / 401 / 403 / 404 / 409 durum kodları
  - Eğitmenin başkasının kursunu düzenleyememesi
  - Ders içeriğine yalnızca kayıttan sonra erişilebilmesi
  - Sayfalama ve filtreleme
  - Swagger dokümanının erişilebilirliği

## Ekran Görüntüleri

| | |
| --- | --- |
| ![Giriş](docs/screenshots/01-giris.png) **Giriş ekranı** | ![Kurs listesi](docs/screenshots/02-kurs-listesi.png) **Kurs listesi** (kategori filtresi + popülerliğe göre sıralama) |
| ![Kurs detayı](docs/screenshots/03-kurs-detay.png) **Kurs detayı** (kayıtlı öğrenci ders içeriğini görüyor) | ![Kurs düzenleme](docs/screenshots/04-kurs-duzenleme.png) **Kurs düzenleme ve bölüm yönetimi** (eğitmen) |
| ![Swagger](docs/screenshots/05-swagger.png) **Swagger: canlı API dokümantasyonu** | ![Mobil](docs/screenshots/06-mobil.png) **Mobil görünüm** (açılır menü) |

## Proje Yapısı

```
├── backend/
│   ├── OnlineKurs.sln
│   ├── src/OnlineKurs.Api/
│   │   ├── Controllers/      # Auth, Courses, Lessons, Enrollments, Instructors
│   │   ├── Data/             # AppDbContext, DataSeeder, Migrations/
│   │   ├── Dtos/             # İstek/cevap modelleri ve doğrulama kuralları
│   │   ├── Entities/         # User, Instructor, Course, Lesson, Enrollment
│   │   ├── Services/         # BCrypt, JWT, oturumdaki kullanıcı, kurs erişim kuralları
│   │   ├── Swagger/          # OpenAPI filtreleri
│   │   └── Program.cs
│   └── tests/OnlineKurs.Tests/  # Unit/ ve Integration/
├── frontend/
│   └── src/
│       ├── api/              # fetch sarmalayıcısı (JWT, hata çevirisi)
│       ├── auth/             # oturum bağlamı
│       ├── components/       # Layout, FormField, Pagination, CourseCard, LessonManager...
│       └── pages/            # Giriş, Kayıt, Liste, Detay, Form, Kurslarım, Kayıtlarım
├── database/schema.sql       # Migration'lardan üretilmiş şema betiği
├── docs/screenshots/
├── docker-compose.yml        # Geliştirme için PostgreSQL
└── .env.example
```

## Yapay Zekâ Aracı Kullanımı

Proje geliştirilirken yapay zekâ destekli bir kodlama asistanından (**Claude Code**) yararlanılmıştır. Kullanım alanları:

- Proje iskeletinin, controller/DTO/entity sınıflarının ve React bileşenlerinin ilk taslaklarının yazılması
- Hataların ayıklanması: örneğin EF Core'un SQL'e çeviremediği bir LINQ projeksiyonunun düzeltilmesi ve arama kutusu ile tarayıcı geçmişi arasındaki bir senkronizasyon hatası
- Test senaryolarının, README'nin ve Swagger açıklamalarının hazırlanması
- Ekranların tarayıcıda otomatik olarak denenmesi ve ekran görüntülerinin alınması

Proje konusu, gereksinimlerin belirlenmesi, geliştirme adımlarının sırası ve yapılan değişikliklerin incelenip kabul edilmesi öğrencinin kendisi tarafından yürütülmüştür.
