# Tasarım: metro hattı

Sitenin görünümünü ve bu görünümün arkasındaki kuralları anlatır.

## Fikir

Kurs, durakları sırayla geçilen bir yoldur; bu yüzden site bir metro ağı gibi çizilir. Benzetme süs değildir, bilgi taşır:

| Metroda | Sitede |
| --- | --- |
| Hat (renk + kod) | Kategori |
| Durak | Bölüm (ders) |
| Son durak | Bitirme sınavı |
| "Buradasınız" | Sıradaki ders |
| Aktarma simgesi (beyaz kapsül, siyah çerçeve) | İkincil düğme, etiket |

## Kurallar

- **Renk içerikten gelir.** Arayüz siyah, beyaz ve açık gridir. Renkli olan her şey bir hattır; kurs sayfasının üst bandı da kursun hattının rengini alır.
- **Renk tek başına bilgi taşımaz.** Her hattın bir kodu (Yazılım `Y`, Veri Bilimi `VB`) ve yanında adı vardır.
- **Yazı tipi:** Sofia Sans ve Sofia Sans Condensed. Sofya şehrinin tabelaları için çizilmiştir, Türkçe harfleri tamdır. Siteyle birlikte sunulur, dış sunucudan yüklenmez.
- **Biçim:** Yuvarlak olan duraktır ya da düğmedir. Gölge, geçişli renk ve çerçeveli kart yoktur; bölümler boşluk, açık gri zemin ve hat çizgisiyle ayrılır.
- **Hareket:** Yalnızca ana sayfadaki harita bir kez çizilir. "Hareketi azalt" ayarı açıksa çizilmez.

## Hat renkleri

`frontend/src/utils/lines.js` içindedir. Üzerindeki yazıyla karşıtlığı en az 4,5:1'dir (testle denetlenir).
Eğitmenin açtığı yeni kategoriye adından türetilen bir kod ve yedek renklerden biri verilir; aynı kategori hep aynı rengi alır.

## Yaklaşımlar

Üç yön düşünüldü: metro hattı, her kursa afiş kapağı, kareli defter. Metro hattı seçildi, çünkü ilerlemeyi de anlatan tek yön oydu.

## Eklenen özellikler

- **Soru-cevap:** Kayıtlı öğrenci dersin altında soru sorar, kursun eğitmeni (veya yönetici) yanıtlar. Soruları yalnızca ders içeriğini görebilenler okur. Soruyu sahibi, kursun eğitmeni ve yönetici silebilir.
- **Eğitmen özeti:** Öğrenci sayısı, tamamlama oranı, gelir ve cevap bekleyen sorular.
- **Şifre değiştirme:** Mevcut şifre istenir.
- **Giriş sınırı:** Aynı e-posta için art arda 5 hatalı denemeden sonra 5 dakika beklenir (429). Hesabın var olup olmadığı belli edilmez.
