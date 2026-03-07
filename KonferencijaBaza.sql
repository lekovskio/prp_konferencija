-- ##########################
-- BRISANJE POSTOJECIH TABELA
-- ##########################
IF OBJECT_ID('Prijava', 'U') IS NOT NULL DROP TABLE Prijava;
IF OBJECT_ID('StavkaAgende', 'U') IS NOT NULL DROP TABLE StavkaAgende;
IF OBJECT_ID('Predavanje', 'U') IS NOT NULL DROP TABLE Predavanje;
IF OBJECT_ID('PravnoLice', 'U') IS NOT NULL DROP TABLE PravnoLice;
IF OBJECT_ID('FizickoLice', 'U') IS NOT NULL DROP TABLE FizickoLice;
IF OBJECT_ID('Ucesnik', 'U') IS NOT NULL DROP TABLE Ucesnik;
IF OBJECT_ID('Karta', 'U') IS NOT NULL DROP TABLE Karta;
IF OBJECT_ID('Sala', 'U') IS NOT NULL DROP TABLE Sala;
IF OBJECT_ID('Mesto', 'U') IS NOT NULL DROP TABLE Mesto;

GO

-- ##########################
-- KREIRANJE TABELA
-- ##########################

CREATE TABLE Mesto (
    PTT INT PRIMARY KEY,
    Naziv NVARCHAR(30) NOT NULL
);

CREATE TABLE Sala (
    IdSala INT PRIMARY KEY IDENTITY(1,1),
    Naziv NVARCHAR(50) NOT NULL,
    Kapacitet INT NOT NULL
);

CREATE TABLE Karta (
    IdKarta INT PRIMARY KEY IDENTITY(1,1),
    Vrsta NVARCHAR(20) NOT NULL,
    Cena DECIMAL(10,2) NOT NULL
);

CREATE TABLE Ucesnik (
    IdUcesnik INT PRIMARY KEY IDENTITY(1,1),
    Email NVARCHAR(255) NOT NULL,
    Adresa NVARCHAR(100) NULL,
    IdMesto INT FOREIGN KEY REFERENCES Mesto(PTT)
);

CREATE TABLE FizickoLice (
    IdUcesnik INT PRIMARY KEY FOREIGN KEY REFERENCES Ucesnik(IdUcesnik) ON DELETE CASCADE,
    Ime NVARCHAR(20) NOT NULL,
    Prezime NVARCHAR(20) NOT NULL,
    JMBG VARCHAR(13) NOT NULL
);

CREATE TABLE PravnoLice (
    IdUcesnik INT PRIMARY KEY FOREIGN KEY REFERENCES Ucesnik(IdUcesnik) ON DELETE CASCADE,
    Naziv NVARCHAR(35) NOT NULL,
    PIB VARCHAR(9) NOT NULL
);

CREATE TABLE Predavanje (
    IdPredavanje INT PRIMARY KEY IDENTITY(1,1),
    Naziv NVARCHAR(50) NOT NULL,
    Datum DATE NOT NULL,
    Vreme TIME NOT NULL,
    IdSala INT FOREIGN KEY REFERENCES Sala(IdSala)
);

CREATE TABLE StavkaAgende (
    IdPredavanje INT FOREIGN KEY REFERENCES Predavanje(IdPredavanje) ON DELETE CASCADE,
    Rb INT NOT NULL,
    Vrsta NVARCHAR(20) NOT NULL,
    Trajanje INT NOT NULL,
    PRIMARY KEY (IdPredavanje, RB)
);

CREATE TABLE Prijava (
    IdUcesnik INT FOREIGN KEY REFERENCES Ucesnik(IdUcesnik),
    IdPredavanje INT FOREIGN KEY REFERENCES Predavanje(IdPredavanje),
    IdKarta INT FOREIGN KEY REFERENCES Karta(IdKarta),
    Datum DATETIME NOT NULL,
    PRIMARY KEY (IdUcesnik, IdPredavanje, Datum)
);
GO

--########
--MESTO
--########

CREATE OR ALTER TRIGGER trg_MestoProvera
ON Mesto
AFTER INSERT, UPDATE
AS
BEGIN
    IF EXISTS (SELECT 1 FROM inserted WHERE PTT <= 0)
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 60001, 'PTT broj mora biti pozitivna vrednost.', 1;
    END
END;
GO

CREATE OR ALTER PROCEDURE sp_UnesiMesto
    @PTT INT,
    @Naziv NVARCHAR(30)
AS
BEGIN
    INSERT INTO Mesto (PTT, Naziv) VALUES (@PTT, @Naziv);
END;
GO

-- UPDATE
CREATE OR ALTER PROCEDURE sp_IzmeniMesto
    @PTT INT,
    @Naziv NVARCHAR(30)
AS
BEGIN
    BEGIN TRY
        UPDATE Mesto SET Naziv = @Naziv WHERE PTT = @PTT;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

-- DELETE
CREATE OR ALTER PROCEDURE sp_ObrisiMesto
    @PTT INT
AS
BEGIN
    DELETE FROM Mesto WHERE PTT = @PTT;
END;
GO

--########
--SALA
--########

CREATE OR ALTER TRIGGER trg_SalaProvera
ON Sala
AFTER INSERT, UPDATE
AS
BEGIN
    IF EXISTS (SELECT 1 FROM inserted WHERE Kapacitet <= 0)
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 60002, 'Kapacitet sale mora biti veći od nule.', 1;
    END
END;
GO

CREATE OR ALTER PROCEDURE sp_UnesiSalu
    @Naziv NVARCHAR(50),
	@Kapacitet INT
AS
BEGIN
    INSERT INTO Sala (Naziv, Kapacitet) VALUES (@Naziv, @Kapacitet);
END;
GO

-- UPDATE
CREATE OR ALTER PROCEDURE sp_IzmeniSalu
    @IdSala INT,
    @Naziv NVARCHAR(50),
    @Kapacitet INT
AS
BEGIN
    BEGIN TRY
        UPDATE Sala SET Naziv = @Naziv, Kapacitet = @Kapacitet WHERE IdSala = @IdSala;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

-- DELETE
CREATE OR ALTER PROCEDURE sp_ObrisiSalu
    @IdSala INT
AS
BEGIN
    DELETE FROM Sala WHERE IdSala = @IdSala;
END;
GO

--########
--KARTA
--########

CREATE OR ALTER TRIGGER trg_KartaProvera
ON Karta
AFTER INSERT, UPDATE
AS
BEGIN
	IF EXISTS (SELECT 1 FROM inserted 
		WHERE Vrsta NOT IN ('VIP', 'Standardna'))
	BEGIN
        ROLLBACK TRANSACTION;
        THROW 60004, 'Nevažeća vrsta karte. Dozvoljene: VIP ili Standardna.', 1;
    END

    IF EXISTS (SELECT 1 FROM inserted WHERE Cena <= 0)
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 60006, 'Cena karte mora biti pozitivna vrednost.', 1;
    END
END;
GO

CREATE OR ALTER PROCEDURE sp_UnesiKartu
    @Vrsta NVARCHAR(20), @Cena DECIMAL(10,2)
AS
BEGIN
    INSERT INTO Karta (Vrsta, Cena) VALUES (@Vrsta, @Cena);
END;
GO

--############
--UCESNIK
--############

CREATE OR ALTER TRIGGER trg_Ucesnik_Email_Provera
ON Ucesnik
AFTER INSERT, UPDATE
AS
BEGIN
    --provera formata email-a i mora imati @ i tačku posle toga
    IF EXISTS (SELECT 1 FROM inserted WHERE Email NOT LIKE '%_@__%.__%')
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60010, 'Neispravan format email adrese (test@test.com).', 1;
    END
END;
GO

--############
--FIZICKO LICE
--############

CREATE OR ALTER TRIGGER trg_FizickoLiceProvera
ON FizickoLice
AFTER INSERT, UPDATE
AS
BEGIN
	
	IF EXISTS (
        SELECT 1 FROM inserted 
        WHERE 
           --provera nedozvoljenih karaktera, sve sto nisu slova i razmak
           Ime LIKE '%[^a-zA-Zа-шА-Ш ]%' OR Prezime LIKE '%[^a-zA-Zа-шА-Ш ]%'
           --provera mesanja pisma u imenu
           OR (Ime LIKE '%[a-zA-Z]%' AND Ime LIKE '%[а-шА-Ш]%')
           --provera mesanja pisma u prezimenu
           OR (Prezime LIKE '%[a-zA-Z]%' AND Prezime LIKE '%[а-шА-Ш]%')
    )
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60013, 'Ime i prezime moraju imati samo slova latinice ili slova ćirilice.', 1;
    END
    -- provera duzine JMBG-a
    IF EXISTS (SELECT 1 FROM inserted WHERE LEN(JMBG) <> 13 OR JMBG LIKE '%[^0-9]%')
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 60003, 'JMBG mora imati tačno 13 cifara.', 1;
    END
END;
GO

CREATE OR ALTER PROCEDURE sp_UnesiFizickoLice
    @Email NVARCHAR(255),
    @Adresa NVARCHAR(100),
    @IdMesto INT,
    @Ime NVARCHAR(20),
    @Prezime NVARCHAR(20),
    @JMBG VARCHAR(13)
AS
BEGIN
    BEGIN TRANSACTION;
    BEGIN TRY
        --unosimo u opstu tabelu Ucesnik
        INSERT INTO Ucesnik (Email, Adresa, IdMesto)
        VALUES (@Email, @Adresa, @IdMesto);

        -- uzimamo id koji je baza upravo generisala
        DECLARE @NoviId INT = SCOPE_IDENTITY();

        -- unosimo u tabelu FizickoLice koristeci taj ID
        INSERT INTO FizickoLice (IdUcesnik, Ime, Prezime, JMBG)
        VALUES (@NoviId, @Ime, @Prezime, @JMBG);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION; -- ponistavanje svih transakcija koje su otvorena
        THROW;
    END CATCH
END;
GO

--UPDATE
CREATE OR ALTER PROCEDURE sp_IzmeniFizickoLice
    @IdUcesnik INT,
    @Email NVARCHAR(255),
    @Adresa NVARCHAR(100),
    @Ime NVARCHAR(20),
    @Prezime NVARCHAR(20)
AS
BEGIN
    BEGIN TRY
        BEGIN TRANSACTION;
            UPDATE Ucesnik SET Email = @Email, Adresa = @Adresa WHERE IdUcesnik = @IdUcesnik;
            UPDATE FizickoLice SET Ime = @Ime, Prezime = @Prezime WHERE IdUcesnik = @IdUcesnik;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

--############
--PRAVNO LICE
--############

CREATE OR ALTER TRIGGER trg_PravnoLiceProvera
ON PravnoLice
AFTER INSERT, UPDATE
AS
BEGIN

	IF EXISTS (
        SELECT 1 FROM inserted 
        WHERE 
           --provera nedozvoljenih karaktera, dozvoljena slova, brojevi i razmak
           Naziv LIKE '%[^a-zA-Zа-шА-Ш0-9 ]%'
           --provera mesanja pisma
           OR (Naziv LIKE '%[a-zA-Z]%' AND Naziv LIKE '%[а-шА-Ш]%')
    )
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60015, 'Naziv firme ima specijalne karktere ili ne koristi samo jedno pismo.', 1;
    END
    --provera tacno 9 cifara i da li su cifre
    IF EXISTS (SELECT 1 FROM inserted WHERE LEN(PIB) <> 9 OR PIB LIKE '%[^0-9]%')
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 60008, 'PIB mora imati tačno 9 cifara.', 1;
    END
END;
GO

CREATE OR ALTER PROCEDURE sp_UnesiPravnoLice
    @Email NVARCHAR(255),
    @Adresa NVARCHAR(100),
    @IdMesto INT,
    @Naziv NVARCHAR(35),
    @PIB VARCHAR(9)
AS
BEGIN
    BEGIN TRY
        BEGIN TRANSACTION;
            -- unos u tabelu Ucesnik
            INSERT INTO Ucesnik (Email, Adresa, IdMesto)
            VALUES (@Email, @Adresa, @IdMesto);

            --uzimanje novog id-a
            DECLARE @NoviId INT = SCOPE_IDENTITY();

            -- unos u tabelu PravnoLice
            INSERT INTO PravnoLice (IdUcesnik, Naziv, PIB)
            VALUES (@NoviId, @Naziv, @PIB);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW; 
    END CATCH
END;
GO

--UPDATE
CREATE OR ALTER PROCEDURE sp_IzmeniPravnoLice
    @IdUcesnik INT,
    @Email NVARCHAR(255),
    @Adresa NVARCHAR(100),
    @Naziv NVARCHAR(20)
AS
BEGIN
    BEGIN TRY
        BEGIN TRANSACTION;
            UPDATE Ucesnik SET Email = @Email, Adresa = @Adresa WHERE IdUcesnik = @IdUcesnik;
            UPDATE PravnoLice SET Naziv = @Naziv WHERE IdUcesnik = @IdUcesnik;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

--############
--PREDAVANJE
--############

CREATE OR ALTER TRIGGER trg_PredavanjeProvera
ON Predavanje AFTER INSERT, UPDATE
AS
BEGIN
    -- provera da naziv nije prazan
    IF EXISTS (SELECT 1 FROM inserted WHERE LTRIM(RTRIM(Naziv)) = '')
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 60007, 'Naziv predavanja ne sme biti prazan.', 1;
    END
END;
GO

CREATE OR ALTER PROCEDURE sp_UnesiPredavanje
    @Naziv NVARCHAR(50),
    @Datum DATE,
    @Vreme TIME,
    @IdSala INT
AS
BEGIN
    BEGIN TRY
        BEGIN TRANSACTION;
            INSERT INTO Predavanje (Naziv, Datum, Vreme, IdSala)
            VALUES (@Naziv, @Datum, @Vreme, @IdSala);
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW; 
    END CATCH
END;
GO

--UPDATE

CREATE OR ALTER PROCEDURE sp_IzmeniPredavanje
    @Id INT,
    @Naziv NVARCHAR(50),
    @Datum DATE,
    @Vreme TIME,
    @IdSala INT
AS
BEGIN
    BEGIN TRY
        UPDATE Predavanje 
        SET Naziv = @Naziv, Datum = @Datum, Vreme = @Vreme, IdSala = @IdSala 
        WHERE IdPredavanje = @Id;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

--#############
--STAVKA AGENDE
--#############

CREATE OR ALTER TRIGGER trg_StavkaAgendeProvera
ON StavkaAgende
AFTER INSERT, UPDATE
AS
BEGIN
    
    IF EXISTS (SELECT 1 FROM inserted 
               WHERE Vrsta NOT IN ('Uvod', 'Glavna', 'Pauza', 'Zaključak'))
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 60004, 'Nevažeća vrsta stavke agende. Dozvoljene: Uvod, Glavna, Pauza, Zaključak.', 1;
    END

    IF EXISTS (SELECT 1 FROM inserted WHERE Trajanje <= 0)
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 60005, 'Trajanje stavke mora biti veće od 0 minuta.', 1;
    END
END;
GO

CREATE OR ALTER PROCEDURE sp_UnesiStavkuAgende
    @IdPredavanje INT,
    @Rb INT,
    @Vrsta NVARCHAR(20),
    @Trajanje INT
AS
BEGIN
    BEGIN TRY
        BEGIN TRANSACTION;
            INSERT INTO StavkaAgende (IdPredavanje, Rb, Vrsta, Trajanje)
            VALUES (@IdPredavanje, @Rb, @Vrsta, @Trajanje);
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW; 
    END CATCH
END;
GO

--UPDATE
CREATE OR ALTER PROCEDURE sp_IzmeniStavkuAgende
    @IdPredavanje INT,
    @Rb INT,
    @Vrsta NVARCHAR(20),
    @Trajanje INT
AS
BEGIN
    BEGIN TRY
        UPDATE StavkaAgende 
        SET Vrsta = @Vrsta, Trajanje = @Trajanje 
        WHERE IdPredavanje = @IdPredavanje AND Rb = @Rb;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

--########
--PRIJAVA
--########

CREATE OR ALTER TRIGGER trg_PrijavaProvera
ON Prijava
AFTER INSERT, UPDATE
AS
BEGIN
    -- datum prijave nije u budućnosti
    IF EXISTS (SELECT 1 FROM inserted WHERE Datum > GETDATE())
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60009, 'Datum prijave ne može biti u budućnosti.', 1;
    END
END;
GO