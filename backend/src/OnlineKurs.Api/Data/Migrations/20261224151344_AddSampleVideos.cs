using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnlineKurs.Api.Data.Migrations
{
    /// <summary>
    /// Örnek içeriği daha önce yüklenmiş veritabanındaki ücretsiz önizleme derslerine bir kez video ekler.
    /// Yalnızca örnek eğitmenlerin kurslarına ve videosu boş olan derslere dokunur.
    /// </summary>
    public partial class AddSampleVideos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE lessons AS l
                SET "VideoUrl" = 'https://www.youtube.com/watch?v=' || v.video
                FROM (VALUES
                    ('C# ile Programlamaya Giriş', 'Kurulum ve İlk Program', 'BnZc_4L0UEY'),
                    ('Git ve GitHub ile Sürüm Kontrolü', 'Sürüm Kontrolü Neden Gerekli?', 'FMHPkdqN1xM'),
                    ('Figma ile Arayüz Tasarımı', 'Figma Arayüzü', 'G_g4iZouf7U'),
                    ('Python Programlamaya Giriş', 'Python''a İlk Adım', '2c8ylB855yU'),
                    ('React ile Modern Web Arayüzleri', 'JSX ve Bileşenler', '0047oAf1eB8'),
                    ('SQL''e Giriş', 'İlişkisel Model', 'EjI95QGY8ZQ'),
                    ('HTML ve CSS ile İlk Web Siten', 'HTML İskeleti', 'ZB0-ma7ILQU'),
                    ('Docker ile Uygulama Yayınlama', 'Konteyner Nedir?', 'Ctxeo0t96XY'),
                    ('Makine Öğrenmesine Giriş', 'Makine Öğrenmesi Nedir?', '7p-an2KTO5o'),
                    ('Kullanıcı Deneyimi (UX) Temelleri', 'UX Nedir?', 'NdKGQY0fsH8'),
                    ('JavaScript Temelleri', 'Değişkenler ve Fonksiyonlar', 'XBb38fj9XzE')
                ) AS v(course, lesson, video), courses AS c, instructors AS i, users AS u
                WHERE c."Title" = v.course AND l."CourseId" = c."Id" AND l."Title" = v.lesson AND l."VideoUrl" IS NULL
                  AND i."Id" = c."InstructorId" AND u."Id" = i."UserId" AND u."Email" LIKE '%@onlinekurs.com';
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Eğitmenlerin sonradan yaptığı değişiklikler ayırt edilemeyeceği için videolar geri alınmaz.
        }
    }
}
