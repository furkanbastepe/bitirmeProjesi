-- ============================================================
-- Model First ile oluşturulan veritabanı script'i.
-- Çalıştırmak için: SQL Server Management Studio veya
-- Visual Studio > SQL Server Object Explorer üzerinde aç ve çalıştır.
-- (Model First'te bu script normalde EDMX > sağ tık >
--  "Generate Database from Model..." ile üretilir.)
-- ============================================================

-- Veritabanını oluştur (yoksa)
IF DB_ID('OkulDB') IS NULL
    CREATE DATABASE OkulDB;
GO

USE OkulDB;
GO

-- Tablolar zaten varsa sil (tekrar çalıştırılabilsin diye)
IF OBJECT_ID('dbo.Ogrenci', 'U') IS NOT NULL DROP TABLE dbo.Ogrenci;
IF OBJECT_ID('dbo.Bolum', 'U')   IS NOT NULL DROP TABLE dbo.Bolum;
IF OBJECT_ID('dbo.Fakulte', 'U') IS NOT NULL DROP TABLE dbo.Fakulte;
GO

-- Fakülte tablosu
CREATE TABLE dbo.Fakulte (
    FakulteId INT IDENTITY(1,1) NOT NULL,
    Ad        NVARCHAR(100)     NOT NULL,
    CONSTRAINT PK_Fakulte PRIMARY KEY (FakulteId)
);
GO

-- Bölüm tablosu (Fakülte'ye bağlı)
CREATE TABLE dbo.Bolum (
    BolumId   INT IDENTITY(1,1) NOT NULL,
    Ad        NVARCHAR(100)     NOT NULL,
    FakulteId INT               NOT NULL,
    CONSTRAINT PK_Bolum PRIMARY KEY (BolumId),
    CONSTRAINT FK_Bolum_Fakulte FOREIGN KEY (FakulteId) REFERENCES dbo.Fakulte (FakulteId)
);
GO

-- Öğrenci tablosu (Bölüm'e bağlı)
CREATE TABLE dbo.Ogrenci (
    OgrenciId INT IDENTITY(1,1) NOT NULL,
    Ad        NVARCHAR(100)     NOT NULL,
    Soyad     NVARCHAR(100)     NOT NULL,
    OgrenciNo NVARCHAR(20)      NOT NULL,
    BolumId   INT               NOT NULL,
    CONSTRAINT PK_Ogrenci PRIMARY KEY (OgrenciId),
    CONSTRAINT FK_Ogrenci_Bolum FOREIGN KEY (BolumId) REFERENCES dbo.Bolum (BolumId)
);
GO

-- ---------- Örnek veriler (Console listeleme dolu görünsün diye) ----------
INSERT INTO dbo.Fakulte (Ad) VALUES (N'Mühendislik Fakültesi'), (N'Fen Fakültesi');
GO

INSERT INTO dbo.Bolum (Ad, FakulteId) VALUES
    (N'Bilgisayar Mühendisliği', 1),
    (N'Elektrik Mühendisliği', 1),
    (N'Matematik', 2);
GO

INSERT INTO dbo.Ogrenci (Ad, Soyad, OgrenciNo, BolumId) VALUES
    (N'Ahmet', N'Yılmaz', N'2021001', 1),
    (N'Ayşe',  N'Demir',  N'2021002', 1),
    (N'Mehmet',N'Kaya',   N'2021003', 3);
GO
