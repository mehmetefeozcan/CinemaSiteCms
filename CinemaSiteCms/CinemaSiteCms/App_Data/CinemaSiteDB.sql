-- =========================================================================
-- CinemaSiteDB SQL Script
-- Tablo Şemaları ve Başlangıç Verileri (Seed Data)
-- Bu veritabanı VARCHAR tipinde ve Turkish_CI_AS dil ayarındadır.
-- =========================================================================

-- Sayfalar Tablosu
CREATE TABLE Sayfalar
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Baslik VARCHAR(100) NOT NULL,
    Icerik VARCHAR(MAX) NOT NULL,
    ResimYolu VARCHAR(250) NULL
);

-- Filmler Tablosu
CREATE TABLE Filmler
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Baslik VARCHAR(150) NOT NULL,
    Ozet VARCHAR(500) NOT NULL,
    Icerik VARCHAR(MAX) NOT NULL,
    Tarih DATETIME NOT NULL,
    ResimYolu VARCHAR(250) NULL,
    Aktif BIT NOT NULL,
    Tur VARCHAR(50) NULL,
    Sure VARCHAR(50) NULL
);

-- Kullanicilar Tablosu
CREATE TABLE Kullanicilar
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    KullaniciAdi VARCHAR(50) NOT NULL,
    Sifre VARCHAR(50) NOT NULL
);

-- -------------------------------------------------------------------------
-- Sayfalar Başlangıç Verileri (Seed Data)
-- -------------------------------------------------------------------------
SET IDENTITY_INSERT Sayfalar ON;

INSERT INTO Sayfalar (Id, Baslik, Icerik, ResimYolu) VALUES
(1, 'Anasayfa', '<p>CinemaSite CMS yardimiyla vizyondaki ve yakinda cikacak filmleri takip edebilir, bilet bilgileri hakkında bilgi alabilirsiniz.</p><p>Proje C#, ASP.NET Web Forms, MSSQL ve OOP standartlarina uygun olarak kodlanmistir.</p>', 'images/hero.jpg'),
(2, 'Hakkimizda', '<p>CinemaSite Sinemalari 1999 yilindan bu yana en son ses teknolojisi (Dolby Atmos) ve son derece rahat VIP koltuklari ile sinemaseverlere hizmet sunmaktadir.</p><p>5 farkli salonumuz ve haftalik yenilenen vizyon filmleri bültenimizle sinema keyfini en üst düzeyde yasatiyoruz.</p>', 'images/about.jpg'),
(3, 'Iletisim', '<p>Bize ulasmak, toplu bilet rezervasyonu yapmak ya da salon kiralamak icik aşağıdaki iletisim kanallarini kullanabilirsiniz:</p><p><b>Telefon:</b> 0212 555 44 33<br/><b>E-posta:</b> bilet@cinemasite.com<br/><b>Adres:</b> Sinema Caddesi No: 45, Besiktas / Istanbul</p>', 'images/contact.jpg');

SET IDENTITY_INSERT Sayfalar OFF;

-- -------------------------------------------------------------------------
-- Filmler Başlangıç Verileri (Seed Data)
-- -------------------------------------------------------------------------
INSERT INTO Filmler (Baslik, Ozet, Icerik, Tarih, ResimYolu, Aktif, Tur, Sure) VALUES
('Inception (Baslangic)', 'Zihnin derinliklerinde gecen aksiyon dolu bir bilim kurgu basyapiti.', '<p>Dom Cobb, insanlarin rüyalarindan en degerli sirlari calabilen yetenekli bir hirsizdir. Ancak bu kez ondan istenen sey imkansizi basarmak, yani bir fikri calmak degil yerlestirmektir.</p>', GETDATE(), 'images/inception.jpg', 1, 'Bilim Kurgu / Aksiyon', '148 dk'),
('Interstellar (Yildizlararasi)', 'Insanligin gelecegini kurtarmak icin uzayda yapilan epik bir yolculuk.', '<p>Eski bir NASA pilotu olan Cooper, küresel bir kitlikla karsi karsiya olan Dünya''da tarimla ugrasmaktadir. Ancak insanligin gelecegini güvence altina almak icin bir grup astronotla birlikte bir solucan deliginden gecerek yasanabilir yeni gezegenler aramaya baslar.</p>', DATEADD(DAY, -2, GETDATE()), 'images/interstellar.jpg', 1, 'Bilim Kurgu / Macera', '169 dk'),
('The Dark Knight (Kara Sövalye)', 'Batman ve onun ezeli düsmani Joker arasindaki psikolojik savas.', '<p>Tehditkar Joker''in ortaya cikisiyla Gotham Sehri kaosa sürüklenir. Batman, adalet mücadelesinde hem kendi fiziksel sinirlarini hem de ahlaki ilkelerini sinamak zorunda kalacaktir.</p>', DATEADD(DAY, -5, GETDATE()), 'images/dark_knight.jpg', 1, 'Aksiyon / Suc', '152 dk');

-- -------------------------------------------------------------------------
-- Yönetici Kullanıcı Bilgileri
-- -------------------------------------------------------------------------
INSERT INTO Kullanicilar (KullaniciAdi, Sifre) VALUES
('admin', '123456');
