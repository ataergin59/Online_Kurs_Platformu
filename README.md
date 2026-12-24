# Online Kurs (E-Öğrenme) Platformu

Eğitmenlerin kurs ve kurs bölümleri (dersler) yayınladığı, öğrencilerin kurslara kayıt olup ders içeriklerine eriştiği bir e-öğrenme platformu.
Proje bir **React** tek sayfa uygulaması, bir **ASP.NET Core Web API** ve bir **PostgreSQL** veritabanından oluşur.
Ek özellik olarak API'nin **OpenAPI (Swagger)** ile canlı dokümantasyonu sunulur.

| | |
| --- | --- |
| **Canlı site** | https://ataergin59.github.io/Online_Kurs_Platformu/ |
| **Canlı API dokümantasyonu (Swagger)** | https://online-kurs-platformu-api.onrender.com/swagger |
| **GitHub deposu** | https://github.com/ataergin59/Online_Kurs_Platformu |
| **Commit geçmişi** | https://github.com/ataergin59/Online_Kurs_Platformu/commits/main (zip içinde: `git log`) |

> Sunucu ücretsiz planda çalıştığı için uykudaysa ilk açılış bir dakika kadar sürebilir. Canlı siteyi denemek için **Kayıt ol** ile öğrenci veya eğitmen hesabı açabilirsiniz; e-posta onayı istenmez.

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
| Ön yüz | React 19, React Router 6, Vite, saf CSS (duyarlı tasarım), Sofia Sans yazı tipi |
| API | ASP.NET Core 8 Web API (controller tabanlı) |
| ORM | Entity Framework Core 8 + Npgsql |
| Veritabanı | PostgreSQL 16 |
| Kimlik doğrulama | JWT (Bearer) + BCrypt şifre hash'leme |
| API dokümantasyonu | OpenAPI 3 / Swagger UI (Swashbuckle) |
| Test | xUnit, ASP.NET Core `WebApplicationFactory`, EF Core InMemory; ön yüzde Node'un yerleşik test aracı |

## Özellikler

**Roller ve yetkiler**

| Rol | Yapabildikleri |
| --- | --- |
| Ziyaretçi | Yayınlanmış kursları listeler, arar, filtreler, kurs detayını ve bölüm başlıklarını görür |
| Öğrenci (`Student`) | Ücretsiz kursa kayıt olur, ücretli kursu sepetten satın alır (demo ödeme), dersleri tamamlar, bitirme sınavına girip sertifika alır, derslerin altında soru sorar, kursu puanlar, favorilere ekler |
| Eğitmen (`Instructor`) | Kurs oluşturur; **yalnızca kendi** kurslarını düzenler/siler, bölüm ve sınav sorusu ekler, kursa kayıtlı öğrencileri görür, soruları yanıtlar, öğrenci sayısı, tamamlama oranı ve satış özetini izler, profilini günceller |
| Yönetici (`Admin`) | Tüm kursları (taslaklar dahil) görür, düzenler, siler; herhangi bir eğitmen adına kurs açar |

**Ekranlar (ön yüz)**

| Ekran | Adres | Açıklama |
| --- | --- | --- |
| Giriş | `/giris` | E-posta + şifre ile giriş |
| Kayıt | `/kayit` | Öğrenci veya eğitmen hesabı oluşturma |
| Kurs listesi | `/` | Kategorilerin metro hattı olarak çizildiği harita, arama, kategori/seviye/fiyat filtresi, sıralama, sayfalama (filtreler adres çubuğunda tutulur) |
| Kurs detayı | `/kurs/:id` | Açıklama, bölümler, kursa kayıt, kayıtlıysa ders içerikleri |
| Kurs ekleme / düzenleme | `/kurs/yeni`, `/kurs/:id/duzenle` | Kurs bilgileri + bölüm ekleme/düzenleme/silme |
| Ders | `/kurs/:id/ders/:lessonId` | Ders notu ve videosu, tamamlama, soru-cevap |
| Bitirme sınavı | `/kurs/:id/sinav` | Bütün bölümler bitince açılır, geçme puanı 70 |
| Sertifika | `/sertifika/:kod` | Yazdırılabilir; kodu bilen herkes doğrulayabilir |
| Eğitmen sayfası | `/egitmen/:id` | Tanıtım ve yayınlanmış kursları |
| Kurslarım | `/kurslarim` | Eğitmen özeti, cevap bekleyen sorular, kurslar (admin için tüm kurslar), öğrenci listesi ve ilerlemeleri |
| Kayıtlarım | `/kayitlarim` | Öğrencinin kursları, ilerlemesi, sertifikaları, kayıttan çıkma |
| Sepet, siparişler, favoriler | `/sepet`, `/siparislerim`, `/favorilerim` | Demo satın alma, sipariş geçmişi, kaydedilen kurslar |
| Hesabım | `/hesabim` | Hesap bilgileri ve şifre değiştirme |
| Profilim | `/profilim` | Eğitmenin herkese açık tanıtım bilgileri |

Arayüz semantik HTML5 (`header`, `nav`, `main`, `article`, `aside`, `section`, `footer`) ile yazılmıştır. Klavye ile kullanım ve ekran okuyucular için etiketler eklenmiştir. Tasarım 360 px telefondan masaüstüne kadar uyumludur: mobilde açılır menü kullanılır, harita listeye, tablolar alt alta satırlara döner. Görünümün kuralları [`docs/tasarim.md`](docs/tasarim.md) dosyasındadır.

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

Örnek verilerde 12 kullanıcı, 9 kategoride 21 kurs (1 tanesi taslak), bu kurslara ait 76 bölüm ve 25 kayıt bulunur. 11 ücretsiz önizleme dersinde YouTube'dan gömülmüş Türkçe bir video vardır; videolar kendi kanallarına aittir.
Tüm örnek hesapların şifresi `Seed:DefaultPassword` değeridir. Örnek ayar dosyasında bu değer **`Demo1234!`** olarak verilmiştir.

| Rol | Ad Soyad | E-posta |
| --- | --- | --- |
| Admin | Sistem Yöneticisi | admin@onlinekurs.com |
| Eğitmen | Ayşe Yılmaz | ayse@onlinekurs.com |
| Eğitmen | Mehmet Kaya | mehmet@onlinekurs.com |
| Eğitmen | Zeynep Demir | zeynep@onlinekurs.com |
| Öğrenci | Ali Öztürk | ali@onlinekurs.com |
| Eğitmen | Can Arslan | can@onlinekurs.com |
| Eğitmen | Derya Aydın | derya@onlinekurs.com |
| Öğrenci | Elif Şahin | elif@onlinekurs.com |
| Öğrenci | Burak Çelik | burak@onlinekurs.com |
| Öğrenci | Selin Koç | selin@onlinekurs.com |
| Öğrenci | Deniz Aksoy | deniz@onlinekurs.com |
| Öğrenci | Mert Yıldız | mert@onlinekurs.com |

## API Uç Noktaları

Uç noktaların tamamı Swagger arayüzünde örnek isteklerle denenebilir: önce `POST /api/auth/login` çağrılır, dönen token **Authorize** düğmesine yapıştırılır.

| Metot | Uç nokta | Yetki | Başarılı | Hata kodları |
| --- | --- | --- | --- | --- |
| POST | `/api/auth/register` | Herkes | 201 | 400, 409 |
| POST | `/api/auth/login` | Herkes | 200 | 400, 401, 429 |
| GET | `/api/auth/me` | Giriş yapmış | 200 | 401 |
| POST | `/api/auth/change-password` | Giriş yapmış | 204 | 400, 401, 429 |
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
| GET | `/api/instructors/me/summary` | Eğitmen | 200 | 401, 403, 404 |
| GET | `/api/courses/{courseId}/lessons/{lessonId}/questions` | Kayıtlı öğrenci, kursun eğitmeni, Admin | 200 | 401, 403, 404 |
| POST | `/api/courses/{courseId}/lessons/{lessonId}/questions` | Kayıtlı öğrenci | 201 | 400, 401, 403, 404 |
| PUT | `/api/courses/{courseId}/lessons/{lessonId}/questions/{id}/answer` | Kursun eğitmeni, Admin | 200 | 400, 401, 403, 404 |
| DELETE | `/api/courses/{courseId}/lessons/{lessonId}/questions/{id}` | Soran öğrenci, kursun eğitmeni, Admin | 204 | 401, 403, 404 |

Sepet ve siparişler (`/api/cart`, `/api/orders/me`), favoriler (`/api/favorites`), değerlendirmeler (`/api/courses/{id}/reviews`), sınav (`/api/courses/{id}/quiz`) ve sertifika (`/api/certificates`) uç noktaları Swagger'da açıklanmıştır.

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

Kursla ilgili diğer tablolar: `lesson_completions`, `lesson_questions`, `quiz_questions`, `certificates`, `reviews`, `favorites`, `cart_items`, `orders`, `order_items`.

- Kurs silinince bölümleri ve kayıtları da silinir (`ON DELETE CASCADE`).
- Kursu olan bir eğitmen profili silinemez (`ON DELETE RESTRICT`).

## Güvenlik

| Gereksinim | Uygulama |
| --- | --- |
| SQL Injection | Tüm sorgular EF Core (LINQ) ile parametreli çalışır. Kullanıcı girdisiyle SQL metni oluşturulmaz; tek ham SQL, örnek videoları ekleyen migration'daki sabit komuttur. Aramada LIKE joker karakterleri (`%`, `_`) kaçışlanır. |
| Şifreler | BCrypt (work factor 11) ile hash'lenir, düz metin hiçbir yerde saklanmaz. Giriş hatasında "kullanıcı yok" ile "şifre yanlış" ayırt edilmez. |
| Kaba kuvvet | Aynı e-posta için art arda 5 hatalı şifre denemesinden sonra 5 dakika beklenir (429). |
| Kimlik doğrulama / yetkilendirme | JWT. İmza, süre, issuer ve audience doğrulanır. `[Authorize(Roles = ...)]` ile rol kontrolü yapılır. Ayrıca sahiplik kontrolü vardır: eğitmen yalnızca kendi kursunu, öğrenci yalnızca kendi kaydını değiştirebilir (aksi hâlde 403). |
| Sunucu tarafı doğrulama | DataAnnotations (`Required`, `StringLength`, `Range`, `EmailAddress`, `RegularExpression`, `IValidatableObject`). Geçersiz istekler 400 döner. Video adresleri yalnızca `http/https` olabilir (`javascript:` engellenir). |
| XSS | React tüm içeriği metin olarak basar (otomatik HTML kodlama). Projede `dangerouslySetInnerHTML` kullanılmaz. Dış bağlantılar `rel="noopener noreferrer"` ile açılır. |
| Gizli bilgiler | `appsettings.Development.json` ve `.env` dosyalarındadır, depoya alınmaz. Uygulama, eksik veya kısa JWT anahtarıyla başlamaz. |
| Hata yönetimi | Beklenmeyen hatalarda yığın izi yerine standart 500 `ProblemDetails` döner. |
| CORS | Yalnızca yapılandırmada izin verilen ön yüz adresi (`Cors:AllowedOrigins`). |

## Testler

```bash
# depo kök klasöründe
dotnet test backend/OnlineKurs.sln
npm --prefix frontend install
npm --prefix frontend test
```

API'de **53** (xUnit), ön yüzde **6** otomatik test bulunur. Testler her push'ta GitHub Actions ile çalışır (`.github/workflows/testler.yml`).

- **Birim testleri** (`tests/OnlineKurs.Tests/Unit`): BCrypt hash/doğrulama, JWT içeriği ve süresi, kayıt/kurs/bölüm girdi doğrulama kuralları, sayfalama hesabı.
- **Ön yüz testleri** (`frontend/tests`): hat renklerinin okunabilirliği, hat kodları, harita geometrisi.
- **Entegrasyon testleri** (`tests/OnlineKurs.Tests/Integration`): API, `WebApplicationFactory` ile bellekte ayağa kaldırılır ve gerçek HTTP istekleriyle test edilir. Veritabanı olarak EF Core InMemory kullanılır, PostgreSQL gerekmez. Kapsanan konular:
  - 201 / 400 / 401 / 403 / 404 / 409 durum kodları
  - Eğitmenin başkasının kursunu düzenleyememesi
  - Ders içeriğine yalnızca kayıttan sonra erişilebilmesi
  - Sayfalama ve filtreleme
  - Sepet, sınav, sertifika, değerlendirme ve soru-cevap akışları
  - Şifre değiştirme ve hatalı giriş sınırı
  - Swagger dokümanının erişilebilirliği

## Ekran Görüntüleri

| | |
| --- | --- |
| ![Giriş](docs/screenshots/01-giris.png) **Giriş ekranı** | ![Kurs listesi](docs/screenshots/02-kurs-listesi.png) **Kurs listesi** (kategoriler metro hattı olarak) |
| ![Kurs detayı](docs/screenshots/03-kurs-detay.png) **Kurs detayı** (kayıtlı öğrencinin ilerlemesi) | ![Kurs düzenleme](docs/screenshots/04-kurs-duzenleme.png) **Kurs düzenleme ve bölüm yönetimi** (eğitmen) |
| ![Swagger](docs/screenshots/05-swagger.png) **Swagger: canlı API dokümantasyonu** | |

## Proje Yapısı

```
├── backend/
│   ├── OnlineKurs.sln
│   ├── src/OnlineKurs.Api/
│   │   ├── Controllers/      # Auth, Courses, Lessons, LessonQuestions, Enrollments, Cart, Quiz...
│   │   ├── Data/             # AppDbContext, DataSeeder, Migrations/
│   │   ├── Dtos/             # İstek/cevap modelleri ve doğrulama kuralları
│   │   ├── Entities/         # User, Course, Lesson, LessonQuestion, Enrollment, Order...
│   │   ├── Services/         # BCrypt, JWT, giriş sınırı, ilerleme, kurs erişim kuralları
│   │   ├── Swagger/          # OpenAPI filtreleri
│   │   └── Program.cs
│   └── tests/OnlineKurs.Tests/  # Unit/ ve Integration/
├── frontend/
│   └── src/
│       ├── api/              # fetch sarmalayıcısı (JWT, hata çevirisi)
│       ├── auth/             # oturum bağlamı
│       ├── components/       # Layout, NetworkMap, Line, CourseCard, QuestionSection...
│       └── pages/            # Giriş, Liste, Kurs, Ders, Sınav, Kurslarım, Kayıtlarım...
├── database/schema.sql       # Migration'lardan üretilmiş şema betiği
├── docs/                     # tasarim.md ve ekran görüntüleri
├── docker-compose.yml        # Geliştirme için PostgreSQL
└── .env.example
```



Proje konusu, gereksinimlerin belirlenmesi, geliştirme adımlarının sırası ve yapılan değişikliklerin incelenip kabul edilmesi öğrencinin kendisi tarafından yürütülmüştür.

## Yapay Zekâ Aracı Kullanımı

Proje geliştirilirken yapay zekâ destekli bir kodlama asistanından (**Claude Code**) yararlanılmıştır. Kullanım alanları:

- Proje iskeletinin, controller/DTO/entity sınıflarının ve React bileşenlerinin ilk taslaklarının yazılması
- Hataların ayıklanması: örneğin EF Core'un SQL'e çeviremediği bir LINQ projeksiyonunun düzeltilmesi ve arama kutusu ile tarayıcı geçmişi arasındaki bir senkronizasyon hatası
- Metro haritası temalı arayüzün, ders altı soru-cevabın, eğitmen özetinin, şifre değiştirmenin ve hatalı giriş sınırının kodlanması; kapsam ve tasarım yönü asistanın önerileri arasından seçilmiştir
- Örnek ders videolarının YouTube'da aranıp seçilmesi
- Testlerin, README'nin ve Swagger açıklamalarının hazırlanması
- Ekranların tarayıcıda otomatik olarak denenmesi ve ekran görüntülerinin alınması

Asistanın doğrudan işlediği commit'lerde yazar olarak "Claude" görünür.
