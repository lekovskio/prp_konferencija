USE master;
GO

IF DB_ID(N'prp_konferencija') IS NOT NULL
BEGIN
    ALTER DATABASE prp_konferencija SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE prp_konferencija;
END
GO

CREATE DATABASE prp_konferencija;
GO

USE prp_konferencija;
GO

-- =========================================================
-- ШЕМЕ
-- =========================================================
CREATE SCHEMA impl;
GO
CREATE SCHEMA spec;
GO
CREATE SCHEMA api_konferencija;
GO

-- =========================================================
-- IMPL ТАБЕЛЕ
-- =========================================================

CREATE TABLE impl.tblMesto
(
    ID      INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    PTT     INT NOT NULL UNIQUE,
    Naziv   NVARCHAR(30) NOT NULL
);
GO

CREATE TABLE impl.tblSala
(
    ID          INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Naziv       NVARCHAR(50) NOT NULL,
    Kapacitet   INT NOT NULL
);
GO

CREATE TABLE impl.tblKarta
(
    ID      INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Vrsta   NVARCHAR(20) NOT NULL,
    Cena    DECIMAL(10,2) NOT NULL
);
GO

CREATE TABLE impl.tblUcesnik
(
    ID          INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Email       NVARCHAR(255) NOT NULL,
    Adresa      NVARCHAR(100) NOT NULL,
    IDMesto     INT NOT NULL,
    CONSTRAINT FK_tblUcesnik_tblMesto
        FOREIGN KEY (IDMesto) REFERENCES impl.tblMesto(ID)
);
GO

CREATE TABLE impl.tblFizickoLice
(
    IDUcesnik   INT NOT NULL PRIMARY KEY,
    Ime         NVARCHAR(20) NOT NULL,
    Prezime     NVARCHAR(20) NOT NULL,
    JMBG        VARCHAR(13) NOT NULL UNIQUE,
    CONSTRAINT FK_tblFizickoLice_tblUcesnik
        FOREIGN KEY (IDUcesnik) REFERENCES impl.tblUcesnik(ID) ON DELETE CASCADE
);
GO

CREATE TABLE impl.tblPravnoLice
(
    IDUcesnik   INT NOT NULL PRIMARY KEY,
    Naziv       NVARCHAR(35) NOT NULL,
    PIB         VARCHAR(9) NOT NULL UNIQUE,
    CONSTRAINT FK_tblPravnoLice_tblUcesnik
        FOREIGN KEY (IDUcesnik) REFERENCES impl.tblUcesnik(ID) ON DELETE CASCADE
);
GO

CREATE TABLE impl.tblPredavanje
(
    ID          INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Naziv       NVARCHAR(50) NOT NULL,
    Datum       DATE NOT NULL,
    Vreme       TIME NOT NULL,
    IDSala      INT NOT NULL,
    CONSTRAINT FK_tblPredavanje_tblSala
        FOREIGN KEY (IDSala) REFERENCES impl.tblSala(ID)
);
GO

CREATE TABLE impl.tblStavkaAgende
(
    IDPredavanje    INT NOT NULL,
    Rb              INT NOT NULL,
    Vrsta           NVARCHAR(20) NOT NULL,
    Trajanje        INT NOT NULL,
    CONSTRAINT PK_tblStavkaAgende PRIMARY KEY (IDPredavanje, Rb),
    CONSTRAINT FK_tblStavkaAgende_tblPredavanje
        FOREIGN KEY (IDPredavanje) REFERENCES impl.tblPredavanje(ID) ON DELETE CASCADE
);
GO

CREATE TABLE impl.tblPrijava
(
    IDUcesnik       INT NOT NULL,
    IDPredavanje    INT NOT NULL,
    IDKarta         INT NOT NULL,
    Datum           DATETIME NOT NULL,
    CONSTRAINT PK_tblPrijava PRIMARY KEY (IDUcesnik, IDPredavanje, Datum),
    CONSTRAINT FK_tblPrijava_tblUcesnik
        FOREIGN KEY (IDUcesnik) REFERENCES impl.tblUcesnik(ID),
    CONSTRAINT FK_tblPrijava_tblPredavanje
        FOREIGN KEY (IDPredavanje) REFERENCES impl.tblPredavanje(ID),
    CONSTRAINT FK_tblPrijava_tblKarta
        FOREIGN KEY (IDKarta) REFERENCES impl.tblKarta(ID)
);
GO

-- =========================================================
-- ЛОГ ТАБЕЛЕ
-- =========================================================

CREATE TABLE impl.tblUcesnikLog
(
    LogID               INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    ActionType          CHAR(3) NOT NULL,
    Old_ID              INT NULL,
    New_ID              INT NULL,
    Old_Email           NVARCHAR(255) NULL,
    New_Email           NVARCHAR(255) NULL,
    Old_Adresa          NVARCHAR(100) NULL,
    New_Adresa          NVARCHAR(100) NULL,
    Old_IDMesto         INT NULL,
    New_IDMesto         INT NULL,
    ChangedAt           DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    ChangedBy           NVARCHAR(128) NOT NULL DEFAULT SUSER_SNAME()
);
GO

CREATE TABLE impl.tblPredavanjeLog
(
    LogID               INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    ActionType          CHAR(3) NOT NULL,
    Old_ID              INT NULL,
    New_ID              INT NULL,
    Old_Naziv           NVARCHAR(50) NULL,
    New_Naziv           NVARCHAR(50) NULL,
    Old_Datum           DATE NULL,
    New_Datum           DATE NULL,
    Old_Vreme           TIME NULL,
    New_Vreme           TIME NULL,
    Old_IDSala          INT NULL,
    New_IDSala          INT NULL,
    ChangedAt           DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    ChangedBy           NVARCHAR(128) NOT NULL DEFAULT SUSER_SNAME()
);
GO

CREATE TABLE impl.tblPrijavaLog
(
    LogID               INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    ActionType          CHAR(3) NOT NULL,
    Old_IDUcesnik       INT NULL,
    New_IDUcesnik       INT NULL,
    Old_IDPredavanje    INT NULL,
    New_IDPredavanje    INT NULL,
    Old_IDKarta         INT NULL,
    New_IDKarta         INT NULL,
    Old_Datum           DATETIME NULL,
    New_Datum           DATETIME NULL,
    ChangedAt           DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    ChangedBy           NVARCHAR(128) NOT NULL DEFAULT SUSER_SNAME()
);
GO

CREATE TABLE impl.tblErrorLog
(
    LogID           INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    ErrorNumber     INT NULL,
    ErrorMessage    NVARCHAR(4000) NULL,
    ProcedureName   NVARCHAR(128) NULL,
    LogDate         DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);
GO

-- =========================================================
-- ИНДЕКСИ
-- =========================================================

CREATE INDEX IX_tblPredavanje_Datum ON impl.tblPredavanje(Datum);
GO
CREATE INDEX IX_tblPrijava_IDUcesnik ON impl.tblPrijava(IDUcesnik);
GO
CREATE INDEX IX_tblPrijava_IDPredavanje ON impl.tblPrijava(IDPredavanje);
GO

-- =========================================================
-- TRIGGER-И
-- =========================================================

CREATE OR ALTER TRIGGER impl.trgMestoProvera 
ON impl.tblMesto
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM inserted WHERE PTT <= 0)
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60001, N'ПТТ број мора бити позитивна вредност.', 1;
    END;

    IF EXISTS (SELECT 1 FROM inserted WHERE PTT < 10000 OR PTT > 99999)
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60029, N'ПТТ број мора имати 5 цифара.', 1;
    END;

    IF EXISTS (SELECT 1 FROM inserted WHERE LTRIM(RTRIM(Naziv)) = N'')
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60002, N'Назив места не сме бити празан.', 1;
    END;

    IF EXISTS (
        SELECT 1
        FROM inserted
        WHERE Naziv LIKE N'%[^A-Za-zŠšĐđČčĆćŽžА-Яа-яЂђЈјЉљЊњЋћЏџ ]%'
    )
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60021, N'Назив места сме да садржи само слова и размак.', 1;
    END;
END;
GO

CREATE TRIGGER impl.trgSalaProvera 
ON impl.tblSala
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM inserted WHERE Kapacitet <= 0)
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60003, N'Капацитет сале мора бити већи од нуле.', 1;
    END;

    IF EXISTS (SELECT 1 FROM inserted WHERE LTRIM(RTRIM(Naziv)) = N'')
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60004, N'Назив сале не сме бити празан.', 1;
    END;

    IF EXISTS (
        SELECT 1
        FROM inserted
        WHERE Naziv LIKE N'%[^A-Za-zŠšĐđČčĆćŽžА-Яа-яЂђЈјЉљЊњЋћЏџ0-9 ]%'
    )
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60022, N'Назив сале сме да садржи само слова, цифре и размак.', 1;
    END;
END;
GO

CREATE TRIGGER impl.trgKartaProvera
ON impl.tblKarta
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM inserted WHERE Vrsta NOT IN (N'VIP', N'Стандардна', N'Пакет'))
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60005, N'Неисправна врста карте. Дозвољене су: VIP, Стандардна и Пакет.', 1;
    END;

    IF EXISTS (SELECT 1 FROM inserted WHERE Cena <= 0)
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60006, N'Цена карте мора бити позитивна вредност.', 1;
    END;
END;
GO

CREATE TRIGGER impl.trgUcesnikProveraILog
ON impl.tblUcesnik
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM inserted WHERE Email NOT LIKE '%_@__%.__%')
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60007, N'Неисправан формат имејл адресе.', 1;
    END;

    IF EXISTS (SELECT 1 FROM inserted WHERE LTRIM(RTRIM(Adresa)) = N'')
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60023, N'Адреса не сме бити празна.', 1;
    END;

    IF EXISTS (
        SELECT 1
        FROM inserted
        WHERE Adresa LIKE N'%[^A-Za-zŠšĐđČčĆćŽžА-Яа-яЂђЈјЉљЊњЋћЏџ0-9 .,/-]%'
    )
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60024, N'Адреса садржи недозвољене знакове.', 1;
    END;

    INSERT INTO impl.tblUcesnikLog
    (
        ActionType, Old_ID, New_ID, Old_Email, New_Email,
        Old_Adresa, New_Adresa, Old_IDMesto, New_IDMesto
    )
    SELECT
        'INS', NULL, i.ID, NULL, i.Email, NULL, i.Adresa, NULL, i.IDMesto
    FROM inserted i
    LEFT JOIN deleted d ON d.ID = i.ID
    WHERE d.ID IS NULL;

    INSERT INTO impl.tblUcesnikLog
    (
        ActionType, Old_ID, New_ID, Old_Email, New_Email,
        Old_Adresa, New_Adresa, Old_IDMesto, New_IDMesto
    )
    SELECT
        'UPD', d.ID, i.ID, d.Email, i.Email, d.Adresa, i.Adresa, d.IDMesto, i.IDMesto
    FROM inserted i
    INNER JOIN deleted d ON d.ID = i.ID;

    INSERT INTO impl.tblUcesnikLog
    (
        ActionType, Old_ID, New_ID, Old_Email, New_Email,
        Old_Adresa, New_Adresa, Old_IDMesto, New_IDMesto
    )
    SELECT
        'DEL', d.ID, NULL, d.Email, NULL, d.Adresa, NULL, d.IDMesto, NULL
    FROM deleted d
    LEFT JOIN inserted i ON i.ID = d.ID
    WHERE i.ID IS NULL;
END;
GO

CREATE TRIGGER impl.trgFizickoLiceProvera
ON impl.tblFizickoLice
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted
        WHERE
            LTRIM(RTRIM(Ime)) = N''
            OR LTRIM(RTRIM(Prezime)) = N''
    )
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60027, N'Име и презиме не смеју бити празни.', 1;
    END;

    IF EXISTS (
        SELECT 1
        FROM inserted
        WHERE
            Ime LIKE N'%[^A-Za-zŠšĐđČčĆćŽžА-Яа-яЂђЈјЉљЊњЋћЏџ ]%'
            OR Prezime LIKE N'%[^A-Za-zŠšĐđČčĆćŽžА-Яа-яЂђЈјЉљЊњЋћЏџ ]%'
    )
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60008, N'Име и презиме смеју да садрже само слова и размак.', 1;
    END;

    IF EXISTS (
        SELECT 1
        FROM inserted
        WHERE LEN(JMBG) <> 13 OR JMBG LIKE '%[^0-9]%'
    )
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60009, N'ЈМБГ мора имати тачно 13 цифара.', 1;
    END;
END;
GO

CREATE TRIGGER impl.trgPravnoLiceProvera
ON impl.tblPravnoLice
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted
        WHERE LTRIM(RTRIM(Naziv)) = N''
    )
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60026, N'Назив правног лица не сме бити празан.', 1;
    END;

    IF EXISTS (
        SELECT 1
        FROM inserted
        WHERE
            Naziv LIKE N'%[^A-Za-zŠšĐđČčĆćŽžА-Яа-яЂђЈјЉљЊњЋћЏџ0-9 ]%'
            OR (
                Naziv LIKE N'%[A-Za-zŠšĐđČčĆćŽž]%'
                AND Naziv LIKE N'%[А-Яа-яЂђЈјЉљЊњЋћЏџ]%'
            )
    )
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60010, N'Назив правног лица сме да садржи само слова једног писма, цифре и размак.', 1;
    END;

    IF EXISTS (
        SELECT 1
        FROM inserted
        WHERE LEN(PIB) <> 9 OR PIB LIKE '%[^0-9]%'
    )
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60011, N'ПИБ мора имати тачно 9 цифара.', 1;
    END;
END;
GO

CREATE TRIGGER impl.trgPredavanjeProveraILog
ON impl.tblPredavanje
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM inserted WHERE LTRIM(RTRIM(Naziv)) = N'')
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60012, N'Назив предавања не сме бити празан.', 1;
    END;

    IF EXISTS (
        SELECT 1
        FROM inserted
        WHERE Naziv LIKE N'%[^A-Za-zŠšĐđČčĆćŽžА-Яа-яЂђЈјЉљЊњЋћЏџ0-9 .#+-]%'
    )
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60025, N'Назив предавања садржи недозвољене знакове.', 1;
    END;

    INSERT INTO impl.tblPredavanjeLog
    (
        ActionType, Old_ID, New_ID, Old_Naziv, New_Naziv,
        Old_Datum, New_Datum, Old_Vreme, New_Vreme, Old_IDSala, New_IDSala
    )
    SELECT
        'INS', NULL, i.ID, NULL, i.Naziv, NULL, i.Datum, NULL, i.Vreme, NULL, i.IDSala
    FROM inserted i
    LEFT JOIN deleted d ON d.ID = i.ID
    WHERE d.ID IS NULL;

    INSERT INTO impl.tblPredavanjeLog
    (
        ActionType, Old_ID, New_ID, Old_Naziv, New_Naziv,
        Old_Datum, New_Datum, Old_Vreme, New_Vreme, Old_IDSala, New_IDSala
    )
    SELECT
        'UPD', d.ID, i.ID, d.Naziv, i.Naziv, d.Datum, i.Datum, d.Vreme, i.Vreme, d.IDSala, i.IDSala
    FROM inserted i
    INNER JOIN deleted d ON d.ID = i.ID;

    INSERT INTO impl.tblPredavanjeLog
    (
        ActionType, Old_ID, New_ID, Old_Naziv, New_Naziv,
        Old_Datum, New_Datum, Old_Vreme, New_Vreme, Old_IDSala, New_IDSala
    )
    SELECT
        'DEL', d.ID, NULL, d.Naziv, NULL, d.Datum, NULL, d.Vreme, NULL, d.IDSala, NULL
    FROM deleted d
    LEFT JOIN inserted i ON i.ID = d.ID
    WHERE i.ID IS NULL;
END;
GO

CREATE TRIGGER impl.trgStavkaAgendeProvera
ON impl.tblStavkaAgende
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM inserted WHERE Vrsta NOT IN (N'Увод', N'Предавање', N'Пауза', N'Закључак', N'Дискусија'))
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60013, N'Неисправна врста ставке агенде.', 1;
    END;

    IF EXISTS (SELECT 1 FROM inserted WHERE Trajanje <= 0)
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60014, N'Трајање ставке агенде мора бити веће од нуле.', 1;
    END;

    IF EXISTS (SELECT 1 FROM inserted WHERE Rb <= 0)
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60015, N'Редни број ставке агенде мора бити позитиван.', 1;
    END;
END;
GO

CREATE TRIGGER impl.trgPrijavaProveraILog
ON impl.tblPrijava
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM inserted WHERE Datum > GETDATE())
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60016, N'Датум пријаве не може бити у будућности.', 1;
    END;

    IF EXISTS (
    SELECT 1
    FROM inserted i
    INNER JOIN impl.tblPredavanje p ON p.ID = i.IDPredavanje
    WHERE i.Datum > DATEADD(SECOND, DATEDIFF(SECOND, '00:00:00', p.Vreme), CAST(p.Datum AS DATETIME))
				)
	BEGIN
		IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
		THROW 60028, N'Датум пријаве не може бити након термина предавања.', 1;
	END;

    INSERT INTO impl.tblPrijavaLog
    (
        ActionType, Old_IDUcesnik, New_IDUcesnik,
        Old_IDPredavanje, New_IDPredavanje,
        Old_IDKarta, New_IDKarta,
        Old_Datum, New_Datum
    )
    SELECT
        'INS', NULL, i.IDUcesnik, NULL, i.IDPredavanje, NULL, i.IDKarta, NULL, i.Datum
    FROM inserted i
    LEFT JOIN deleted d
        ON d.IDUcesnik = i.IDUcesnik
       AND d.IDPredavanje = i.IDPredavanje
       AND d.Datum = i.Datum
    WHERE d.IDUcesnik IS NULL;

    INSERT INTO impl.tblPrijavaLog
    (
        ActionType, Old_IDUcesnik, New_IDUcesnik,
        Old_IDPredavanje, New_IDPredavanje,
        Old_IDKarta, New_IDKarta,
        Old_Datum, New_Datum
    )
    SELECT
        'UPD', d.IDUcesnik, i.IDUcesnik, d.IDPredavanje, i.IDPredavanje, d.IDKarta, i.IDKarta, d.Datum, i.Datum
    FROM inserted i
    INNER JOIN deleted d
        ON d.IDUcesnik = i.IDUcesnik
       AND d.IDPredavanje = i.IDPredavanje
       AND d.Datum = i.Datum;

    INSERT INTO impl.tblPrijavaLog
    (
        ActionType, Old_IDUcesnik, New_IDUcesnik,
        Old_IDPredavanje, New_IDPredavanje,
        Old_IDKarta, New_IDKarta,
        Old_Datum, New_Datum
    )
    SELECT
        'DEL', d.IDUcesnik, NULL, d.IDPredavanje, NULL, d.IDKarta, NULL, d.Datum, NULL
    FROM deleted d
    LEFT JOIN inserted i
        ON i.IDUcesnik = d.IDUcesnik
       AND i.IDPredavanje = d.IDPredavanje
       AND i.Datum = d.Datum
    WHERE i.IDUcesnik IS NULL;
END;
GO

-- =========================================================
-- IMPL VIEW-ОВИ
-- =========================================================

CREATE VIEW impl.vwMesto
AS
SELECT
    m.ID,
    m.PTT,
    m.Naziv
FROM impl.tblMesto m;
GO

CREATE VIEW impl.vwSala
AS
SELECT
    s.ID,
    s.Naziv,
    s.Kapacitet
FROM impl.tblSala s;
GO

CREATE VIEW impl.vwKarta
AS
SELECT
    k.ID,
    k.Vrsta,
    k.Cena
FROM impl.tblKarta k;
GO

CREATE VIEW impl.vwUcesnik
AS
SELECT
    u.ID,
    u.Email,
    u.Adresa,
    u.IDMesto,
    m.PTT,
    m.Naziv AS NazivMesta,
    CASE
        WHEN fl.IDUcesnik IS NOT NULL THEN N'Физичко лице'
        WHEN pl.IDUcesnik IS NOT NULL THEN N'Правно лице'
        ELSE N'Непознато'
    END AS TipUcesnika,
    fl.Ime,
    fl.Prezime,
    fl.JMBG,
    pl.Naziv AS NazivPravnogLica,
    pl.PIB
FROM impl.tblUcesnik u
INNER JOIN impl.tblMesto m ON m.ID = u.IDMesto
LEFT JOIN impl.tblFizickoLice fl ON fl.IDUcesnik = u.ID
LEFT JOIN impl.tblPravnoLice pl ON pl.IDUcesnik = u.ID;
GO

CREATE VIEW impl.vwPredavanje
AS
SELECT
    p.ID,
    p.Naziv,
    p.Datum,
    p.Vreme,
    p.IDSala,
    s.Naziv AS NazivSale,
    s.Kapacitet
FROM impl.tblPredavanje p
INNER JOIN impl.tblSala s ON s.ID = p.IDSala;
GO

CREATE VIEW impl.vwStavkaAgende
AS
SELECT
    sa.IDPredavanje,
    sa.Rb,
    sa.Vrsta,
    sa.Trajanje,
    p.Naziv AS NazivPredavanja
FROM impl.tblStavkaAgende sa
INNER JOIN impl.tblPredavanje p ON p.ID = sa.IDPredavanje;
GO

CREATE VIEW impl.vwPrijava
AS
SELECT
    pr.IDUcesnik,
    pr.IDPredavanje,
    pr.IDKarta,
    pr.Datum,
    u.Email,
    COALESCE(fl.Ime + N' ' + fl.Prezime, pl.Naziv) AS UcesnikNaziv,
    p.Naziv AS NazivPredavanja,
    p.Datum AS DatumPredavanja,
    p.Vreme AS VremePredavanja,
    k.Vrsta AS VrstaKarte,
    k.Cena
FROM impl.tblPrijava pr
INNER JOIN impl.tblUcesnik u ON u.ID = pr.IDUcesnik
LEFT JOIN impl.tblFizickoLice fl ON fl.IDUcesnik = u.ID
LEFT JOIN impl.tblPravnoLice pl ON pl.IDUcesnik = u.ID
INNER JOIN impl.tblPredavanje p ON p.ID = pr.IDPredavanje
INNER JOIN impl.tblKarta k ON k.ID = pr.IDKarta;
GO



-- =========================================================
-- SPEC VIEW-ОВИ
-- =========================================================

CREATE VIEW spec.vw_MESTO
WITH ENCRYPTION
AS
SELECT
    [ID]        = v.ID,
    [PTT]       = v.PTT,
    [Naziv]     = v.Naziv
FROM impl.vwMesto v;
GO

CREATE VIEW spec.vw_SALA
WITH ENCRYPTION
AS
SELECT
    [ID]            = v.ID,
    [Naziv]         = v.Naziv,
    [Kapacitet]     = v.Kapacitet
FROM impl.vwSala v;
GO

CREATE VIEW spec.vw_KARTA
WITH ENCRYPTION
AS
SELECT
    [ID]        = v.ID,
    [Vrsta]     = v.Vrsta,
    [Cena]      = v.Cena
FROM impl.vwKarta v;
GO

CREATE VIEW spec.vw_UCESNIK
WITH ENCRYPTION
AS
SELECT
    [ID]                    = v.ID,
    [Имејл]                 = v.Email,
    [Адреса]                = v.Adresa,
    [ID места]              = v.IDMesto,
    [ПТТ]                   = v.PTT,
    [Место]                 = v.NazivMesta,
    [Тип учесника]          = v.TipUcesnika,
    [Име]                   = v.Ime,
    [Презиме]               = v.Prezime,
    [ЈМБГ]                  = v.JMBG,
    [Назив правног лица]    = v.NazivPravnogLica,
    [ПИБ]                   = v.PIB
FROM impl.vwUcesnik v;
GO

CREATE VIEW spec.vw_PREDAVANJE
WITH ENCRYPTION
AS
SELECT
    [ID]                = v.ID,
    [Назив]             = v.Naziv,
    [Датум]             = v.Datum,
    [Време]             = v.Vreme,
    [ID сале]           = v.IDSala,
    [Сала]              = v.NazivSale,
    [Капацитет сале]    = v.Kapacitet
FROM impl.vwPredavanje v;
GO

CREATE VIEW spec.vw_STAVKA_AGENDE
WITH ENCRYPTION
AS
SELECT
    [ID предавања]      = v.IDPredavanje,
    [Редни број]        = v.Rb,
    [Врста]             = v.Vrsta,
    [Трајање]           = v.Trajanje,
    [Предавање]         = v.NazivPredavanja
FROM impl.vwStavkaAgende v;
GO

CREATE VIEW spec.vw_PRIJAVA
WITH ENCRYPTION
AS
SELECT
    [ID учесника]       = v.IDUcesnik,
    [Учесник]           = v.UcesnikNaziv,
    [Имејл]             = v.Email,
    [ID предавања]      = v.IDPredavanje,
    [Предавање]         = v.NazivPredavanja,
    [Датум предавања]   = v.DatumPredavanja,
    [Време предавања]   = v.VremePredavanja,
    [ID карте]          = v.IDKarta,
    [Врста карте]       = v.VrstaKarte,
    [Цена карте]        = v.Cena,
    [Датум пријаве]     = v.Datum
FROM impl.vwPrijava v;
GO

-- =========================================================
-- API VIEW-ОВИ
-- =========================================================

CREATE VIEW api_konferencija.MESTO
WITH ENCRYPTION
AS
SELECT * FROM spec.vw_MESTO;
GO

CREATE VIEW api_konferencija.SALA
WITH ENCRYPTION
AS
SELECT * FROM spec.vw_SALA;
GO

CREATE VIEW api_konferencija.KARTA
WITH ENCRYPTION
AS
SELECT * FROM spec.vw_KARTA;
GO

CREATE VIEW api_konferencija.UCESNIK
WITH ENCRYPTION
AS
SELECT * FROM spec.vw_UCESNIK;
GO

CREATE VIEW api_konferencija.PREDAVANJE
WITH ENCRYPTION
AS
SELECT * FROM spec.vw_PREDAVANJE;
GO

CREATE VIEW api_konferencija.STAVKA_AGENDE
WITH ENCRYPTION
AS
SELECT * FROM spec.vw_STAVKA_AGENDE;
GO

CREATE VIEW api_konferencija.PRIJAVA
WITH ENCRYPTION
AS
SELECT * FROM spec.vw_PRIJAVA;
GO

-- =========================================================
-- SPEC PROCEDURE
-- =========================================================

CREATE PROCEDURE spec.uprInsertMesto
    @PTT INT,
    @Naziv NVARCHAR(30)
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        INSERT INTO impl.tblMesto(PTT, Naziv)
        VALUES (@PTT, @Naziv);
    END TRY
    BEGIN CATCH
        INSERT INTO impl.tblErrorLog(ErrorNumber, ErrorMessage, ProcedureName)
        VALUES(ERROR_NUMBER(), ERROR_MESSAGE(), N'spec.uprInsertMesto');
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE spec.uprUpdateMesto
    @ID INT,
    @PTT INT,
    @Naziv NVARCHAR(30)
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        UPDATE impl.tblMesto
        SET PTT = @PTT,
            Naziv = @Naziv
        WHERE ID = @ID;

        IF @@ROWCOUNT = 0
            THROW 60101, N'Место са прослеђеним идентификатором не постоји.', 1;
    END TRY
    BEGIN CATCH
        INSERT INTO impl.tblErrorLog(ErrorNumber, ErrorMessage, ProcedureName)
        VALUES(ERROR_NUMBER(), ERROR_MESSAGE(), N'spec.uprUpdateMesto');
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE spec.uprDeleteMesto
    @ID INT
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM impl.tblUcesnik WHERE IDMesto = @ID)
            THROW 60119, N'Постоје учесници који су везани за ово место. Прво обришите учеснике.', 1;

        DELETE FROM impl.tblMesto
        WHERE ID = @ID;

        IF @@ROWCOUNT = 0
            THROW 60102, N'Место са прослеђеним идентификатором не постоји.', 1;
    END TRY
    BEGIN CATCH
        INSERT INTO impl.tblErrorLog(ErrorNumber, ErrorMessage, ProcedureName)
        VALUES(ERROR_NUMBER(), ERROR_MESSAGE(), N'spec.uprDeleteMesto');
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE spec.uprInsertSala
    @Naziv NVARCHAR(50),
    @Kapacitet INT
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        INSERT INTO impl.tblSala(Naziv, Kapacitet)
        VALUES (@Naziv, @Kapacitet);
    END TRY
    BEGIN CATCH
        INSERT INTO impl.tblErrorLog(ErrorNumber, ErrorMessage, ProcedureName)
        VALUES(ERROR_NUMBER(), ERROR_MESSAGE(), N'spec.uprInsertSala');
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE spec.uprUpdateSala
    @ID INT,
    @Naziv NVARCHAR(50),
    @Kapacitet INT
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        UPDATE impl.tblSala
        SET Naziv = @Naziv,
            Kapacitet = @Kapacitet
        WHERE ID = @ID;

        IF @@ROWCOUNT = 0
            THROW 60103, N'Сала са прослеђеним идентификатором не постоји.', 1;
    END TRY
    BEGIN CATCH
        INSERT INTO impl.tblErrorLog(ErrorNumber, ErrorMessage, ProcedureName)
        VALUES(ERROR_NUMBER(), ERROR_MESSAGE(), N'spec.uprUpdateSala');
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE spec.uprDeleteSala
    @ID INT
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM impl.tblPredavanje WHERE IDSala = @ID)
            THROW 60120, N'У наведеној сали су већ заказана предавања. Није дозвољено брисање сале.', 1;

        DELETE FROM impl.tblSala
        WHERE ID = @ID;

        IF @@ROWCOUNT = 0
            THROW 60104, N'Сала са прослеђеним идентификатором не постоји.', 1;
    END TRY
    BEGIN CATCH
        INSERT INTO impl.tblErrorLog(ErrorNumber, ErrorMessage, ProcedureName)
        VALUES(ERROR_NUMBER(), ERROR_MESSAGE(), N'spec.uprDeleteSala');
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE spec.uprInsertKarta
    @Vrsta NVARCHAR(20),
    @Cena DECIMAL(10,2)
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        INSERT INTO impl.tblKarta(Vrsta, Cena)
        VALUES (@Vrsta, @Cena);
    END TRY
    BEGIN CATCH
        INSERT INTO impl.tblErrorLog(ErrorNumber, ErrorMessage, ProcedureName)
        VALUES(ERROR_NUMBER(), ERROR_MESSAGE(), N'spec.uprInsertKarta');
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE spec.uprUpdateKarta
    @ID INT,
    @Vrsta NVARCHAR(20),
    @Cena DECIMAL(10,2)
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        UPDATE impl.tblKarta
        SET Vrsta = @Vrsta,
            Cena = @Cena
        WHERE ID = @ID;

        IF @@ROWCOUNT = 0
            THROW 60105, N'Карта са прослеђеним идентификатором не постоји.', 1;
    END TRY
    BEGIN CATCH
        INSERT INTO impl.tblErrorLog(ErrorNumber, ErrorMessage, ProcedureName)
        VALUES(ERROR_NUMBER(), ERROR_MESSAGE(), N'spec.uprUpdateKarta');
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE spec.uprDeleteKarta
    @ID INT
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        DELETE FROM impl.tblKarta WHERE ID = @ID;

        IF @@ROWCOUNT = 0
            THROW 60106, N'Карта са прослеђеним идентификатором не постоји.', 1;
    END TRY
    BEGIN CATCH
        INSERT INTO impl.tblErrorLog(ErrorNumber, ErrorMessage, ProcedureName)
        VALUES(ERROR_NUMBER(), ERROR_MESSAGE(), N'spec.uprDeleteKarta');
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE spec.uprInsertFizickoLice
    @Email NVARCHAR(255),
    @Adresa NVARCHAR(100),
    @IDMesto INT,
    @Ime NVARCHAR(20),
    @Prezime NVARCHAR(20),
    @JMBG VARCHAR(13)
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        IF EXISTS (SELECT 1 FROM impl.tblFizickoLice WHERE JMBG = @JMBG)
            THROW 60107, N'Физичко лице са тим ЈМБГ већ постоји.', 1;

        INSERT INTO impl.tblUcesnik(Email, Adresa, IDMesto)
        VALUES (@Email, @Adresa, @IDMesto);

        DECLARE @NoviID INT = SCOPE_IDENTITY();

        INSERT INTO impl.tblFizickoLice(IDUcesnik, Ime, Prezime, JMBG)
        VALUES (@NoviID, @Ime, @Prezime, @JMBG);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        INSERT INTO impl.tblErrorLog(ErrorNumber, ErrorMessage, ProcedureName)
        VALUES(ERROR_NUMBER(), ERROR_MESSAGE(), N'spec.uprInsertFizickoLice');
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE spec.uprUpdateFizickoLice
    @IDUcesnik INT,
    @Email NVARCHAR(255),
    @Adresa NVARCHAR(100),
    @IDMesto INT,
    @Ime NVARCHAR(20),
    @Prezime NVARCHAR(20)
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE impl.tblUcesnik
        SET Email = @Email,
            Adresa = @Adresa,
            IDMesto = @IDMesto
        WHERE ID = @IDUcesnik;

        IF @@ROWCOUNT = 0
            THROW 60108, N'Учесник са прослеђеним идентификатором не постоји.', 1;

        UPDATE impl.tblFizickoLice
        SET Ime = @Ime,
            Prezime = @Prezime
        WHERE IDUcesnik = @IDUcesnik;

        IF @@ROWCOUNT = 0
            THROW 60109, N'Физичко лице са прослеђеним идентификатором не постоји.', 1;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        INSERT INTO impl.tblErrorLog(ErrorNumber, ErrorMessage, ProcedureName)
        VALUES(ERROR_NUMBER(), ERROR_MESSAGE(), N'spec.uprUpdateFizickoLice');
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE spec.uprInsertPravnoLice
    @Email NVARCHAR(255),
    @Adresa NVARCHAR(100),
    @IDMesto INT,
    @Naziv NVARCHAR(35),
    @PIB VARCHAR(9)
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        IF EXISTS (SELECT 1 FROM impl.tblPravnoLice WHERE PIB = @PIB)
            THROW 60110, N'Правно лице са тим ПИБ већ постоји.', 1;

        INSERT INTO impl.tblUcesnik(Email, Adresa, IDMesto)
        VALUES (@Email, @Adresa, @IDMesto);

        DECLARE @NoviID INT = SCOPE_IDENTITY();

        INSERT INTO impl.tblPravnoLice(IDUcesnik, Naziv, PIB)
        VALUES (@NoviID, @Naziv, @PIB);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        INSERT INTO impl.tblErrorLog(ErrorNumber, ErrorMessage, ProcedureName)
        VALUES(ERROR_NUMBER(), ERROR_MESSAGE(), N'spec.uprInsertPravnoLice');
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE spec.uprUpdatePravnoLice
    @IDUcesnik INT,
    @Email NVARCHAR(255),
    @Adresa NVARCHAR(100),
    @IDMesto INT,
    @Naziv NVARCHAR(35)
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE impl.tblUcesnik
        SET Email = @Email,
            Adresa = @Adresa,
            IDMesto = @IDMesto
        WHERE ID = @IDUcesnik;

        IF @@ROWCOUNT = 0
            THROW 60111, N'Учесник са прослеђеним идентификатором не постоји.', 1;

        UPDATE impl.tblPravnoLice
        SET Naziv = @Naziv
        WHERE IDUcesnik = @IDUcesnik;

        IF @@ROWCOUNT = 0
            THROW 60112, N'Правно лице са прослеђеним идентификатором не постоји.', 1;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        INSERT INTO impl.tblErrorLog(ErrorNumber, ErrorMessage, ProcedureName)
        VALUES(ERROR_NUMBER(), ERROR_MESSAGE(), N'spec.uprUpdatePravnoLice');
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE spec.uprDeleteUcesnik
    @IDUcesnik INT
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM impl.tblPrijava WHERE IDUcesnik = @IDUcesnik)
            THROW 60121, N'Наведени учесник има активне пријаве за предавања. Није дозвољено брисање.', 1;

        DELETE FROM impl.tblUcesnik
        WHERE ID = @IDUcesnik;

        IF @@ROWCOUNT = 0
            THROW 60113, N'Учесник са прослеђеним идентификатором не постоји.', 1;
    END TRY
    BEGIN CATCH
        INSERT INTO impl.tblErrorLog(ErrorNumber, ErrorMessage, ProcedureName)
        VALUES(ERROR_NUMBER(), ERROR_MESSAGE(), N'spec.uprDeleteUcesnik');
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE spec.uprInsertPredavanje
    @Naziv NVARCHAR(50),
    @Datum DATE,
    @Vreme TIME,
    @IDSala INT
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM impl.tblSala WHERE ID = @IDSala)
            THROW 60122, N'Не постоји наведена сала у бази. Није могуће регистровати предавање.', 1;

        INSERT INTO impl.tblPredavanje(Naziv, Datum, Vreme, IDSala)
        VALUES (@Naziv, @Datum, @Vreme, @IDSala);
    END TRY
    BEGIN CATCH
        INSERT INTO impl.tblErrorLog(ErrorNumber, ErrorMessage, ProcedureName)
        VALUES(ERROR_NUMBER(), ERROR_MESSAGE(), N'spec.uprInsertPredavanje');
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE spec.uprUpdatePredavanje
    @ID INT,
    @Naziv NVARCHAR(50),
    @Datum DATE,
    @Vreme TIME,
    @IDSala INT
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        UPDATE impl.tblPredavanje
        SET Naziv = @Naziv,
            Datum = @Datum,
            Vreme = @Vreme,
            IDSala = @IDSala
        WHERE ID = @ID;

        IF @@ROWCOUNT = 0
            THROW 60114, N'Предавање са прослеђеним идентификатором не постоји.', 1;
    END TRY
    BEGIN CATCH
        INSERT INTO impl.tblErrorLog(ErrorNumber, ErrorMessage, ProcedureName)
        VALUES(ERROR_NUMBER(), ERROR_MESSAGE(), N'spec.uprUpdatePredavanje');
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE spec.uprDeletePredavanje
    @ID INT
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM impl.tblPrijava WHERE IDPredavanje = @ID)
            THROW 60123, N'За ово предавање већ постоје пријављени учесници. Брисање је онемогућено.', 1;

        IF EXISTS (SELECT 1 FROM impl.tblStavkaAgende WHERE IDPredavanje = @ID)
            RAISERROR(N'Брисањем предавања аутоматски ће бити обрисане и све ставке његове агенде.', 10, 1);

        DELETE FROM impl.tblPredavanje
        WHERE ID = @ID;

        IF @@ROWCOUNT = 0
            THROW 60115, N'Предавање са прослеђеним идентификатором не постоји.', 1;
    END TRY
    BEGIN CATCH
        INSERT INTO impl.tblErrorLog(ErrorNumber, ErrorMessage, ProcedureName)
        VALUES(ERROR_NUMBER(), ERROR_MESSAGE(), N'spec.uprDeletePredavanje');
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE spec.uprInsertStavkaAgende
    @IDPredavanje INT,
    @Rb INT,
    @Vrsta NVARCHAR(20),
    @Trajanje INT
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        INSERT INTO impl.tblStavkaAgende(IDPredavanje, Rb, Vrsta, Trajanje)
        VALUES (@IDPredavanje, @Rb, @Vrsta, @Trajanje);
    END TRY
    BEGIN CATCH
        INSERT INTO impl.tblErrorLog(ErrorNumber, ErrorMessage, ProcedureName)
        VALUES(ERROR_NUMBER(), ERROR_MESSAGE(), N'spec.uprInsertStavkaAgende');
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE spec.uprUpdateStavkaAgende
    @IDPredavanje INT,
    @Rb INT,
    @Vrsta NVARCHAR(20),
    @Trajanje INT
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        UPDATE impl.tblStavkaAgende
        SET Vrsta = @Vrsta,
            Trajanje = @Trajanje
        WHERE IDPredavanje = @IDPredavanje
          AND Rb = @Rb;

        IF @@ROWCOUNT = 0
            THROW 60116, N'Ставка агенде са прослеђеним кључем не постоји.', 1;
    END TRY
    BEGIN CATCH
        INSERT INTO impl.tblErrorLog(ErrorNumber, ErrorMessage, ProcedureName)
        VALUES(ERROR_NUMBER(), ERROR_MESSAGE(), N'spec.uprUpdateStavkaAgende');
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE spec.uprDeleteStavkaAgende
    @IDPredavanje INT,
    @Rb INT
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        DELETE FROM impl.tblStavkaAgende
        WHERE IDPredavanje = @IDPredavanje
          AND Rb = @Rb;

        IF @@ROWCOUNT = 0
            THROW 60117, N'Ставка агенде са прослеђеним кључем не постоји.', 1;
    END TRY
    BEGIN CATCH
        INSERT INTO impl.tblErrorLog(ErrorNumber, ErrorMessage, ProcedureName)
        VALUES(ERROR_NUMBER(), ERROR_MESSAGE(), N'spec.uprDeleteStavkaAgende');
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE spec.uprInsertPrijava
    @IDUcesnik INT,
    @IDPredavanje INT,
    @IDKarta INT,
    @Datum DATETIME
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM impl.tblUcesnik WHERE ID = @IDUcesnik)
            THROW 60124, N'Не постоји наведени учесник. Није могуће креирати пријаву.', 1;

        IF NOT EXISTS (SELECT 1 FROM impl.tblPredavanje WHERE ID = @IDPredavanje)
            THROW 60125, N'Не постоји наведено предавање. Није могуће креирати пријаву.', 1;

        IF NOT EXISTS (SELECT 1 FROM impl.tblKarta WHERE ID = @IDKarta)
            THROW 60126, N'Одабрани тип карте не постоји у систему.', 1;

        INSERT INTO impl.tblPrijava(IDUcesnik, IDPredavanje, IDKarta, Datum)
        VALUES (@IDUcesnik, @IDPredavanje, @IDKarta, @Datum);
    END TRY
    BEGIN CATCH
        INSERT INTO impl.tblErrorLog(ErrorNumber, ErrorMessage, ProcedureName)
        VALUES(ERROR_NUMBER(), ERROR_MESSAGE(), N'spec.uprInsertPrijava');
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE spec.uprDeletePrijava
    @IDUcesnik INT,
    @IDPredavanje INT,
    @Datum DATETIME
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        DELETE FROM impl.tblPrijava
        WHERE IDUcesnik = @IDUcesnik
          AND IDPredavanje = @IDPredavanje
          AND Datum = @Datum;

        IF @@ROWCOUNT = 0
            THROW 60118, N'Пријава са прослеђеним кључем не постоји.', 1;
    END TRY
    BEGIN CATCH
        INSERT INTO impl.tblErrorLog(ErrorNumber, ErrorMessage, ProcedureName)
        VALUES(ERROR_NUMBER(), ERROR_MESSAGE(), N'spec.uprDeletePrijava');
        THROW;
    END CATCH
END;
GO

-- =========================================================
-- API PROCEDURE
-- =========================================================

CREATE PROCEDURE api_konferencija.UbaciMesto
    @PTT INT,
    @Naziv NVARCHAR(30)
WITH ENCRYPTION
AS
BEGIN
    EXEC spec.uprInsertMesto @PTT, @Naziv;
END;
GO

CREATE PROCEDURE api_konferencija.PromeniMesto
    @ID INT,
    @PTT INT,
    @Naziv NVARCHAR(30)
WITH ENCRYPTION
AS
BEGIN
    EXEC spec.uprUpdateMesto @ID, @PTT, @Naziv;
END;
GO

CREATE PROCEDURE api_konferencija.IzbaciMesto
    @ID INT
WITH ENCRYPTION
AS
BEGIN
    EXEC spec.uprDeleteMesto @ID;
END;
GO

CREATE PROCEDURE api_konferencija.UbaciSalu
    @Naziv NVARCHAR(50),
    @Kapacitet INT
WITH ENCRYPTION
AS
BEGIN
    EXEC spec.uprInsertSala @Naziv, @Kapacitet;
END;
GO

CREATE PROCEDURE api_konferencija.PromeniSalu
    @ID INT,
    @Naziv NVARCHAR(50),
    @Kapacitet INT
WITH ENCRYPTION
AS
BEGIN
    EXEC spec.uprUpdateSala @ID, @Naziv, @Kapacitet;
END;
GO

CREATE PROCEDURE api_konferencija.IzbaciSalu
    @ID INT
WITH ENCRYPTION
AS
BEGIN
    EXEC spec.uprDeleteSala @ID;
END;
GO

CREATE PROCEDURE api_konferencija.UbaciKartu
    @Vrsta NVARCHAR(20),
    @Cena DECIMAL(10,2)
WITH ENCRYPTION
AS
BEGIN
    EXEC spec.uprInsertKarta @Vrsta, @Cena;
END;
GO

CREATE PROCEDURE api_konferencija.PromeniKartu
    @ID INT,
    @Vrsta NVARCHAR(20),
    @Cena DECIMAL(10,2)
WITH ENCRYPTION
AS
BEGIN
    EXEC spec.uprUpdateKarta @ID, @Vrsta, @Cena;
END;
GO

CREATE PROCEDURE api_konferencija.IzbaciKartu
    @ID INT
WITH ENCRYPTION
AS
BEGIN
    EXEC spec.uprDeleteKarta @ID;
END;
GO

CREATE PROCEDURE api_konferencija.UbaciFizickoLice
    @Email NVARCHAR(255),
    @Adresa NVARCHAR(100),
    @IDMesto INT,
    @Ime NVARCHAR(20),
    @Prezime NVARCHAR(20),
    @JMBG VARCHAR(13)
WITH ENCRYPTION
AS
BEGIN
    EXEC spec.uprInsertFizickoLice
        @Email, @Adresa, @IDMesto, @Ime, @Prezime, @JMBG;
END;
GO

CREATE PROCEDURE api_konferencija.PromeniFizickoLice
    @IDUcesnik INT,
    @Email NVARCHAR(255),
    @Adresa NVARCHAR(100),
    @IDMesto INT,
    @Ime NVARCHAR(20),
    @Prezime NVARCHAR(20)
WITH ENCRYPTION
AS
BEGIN
    EXEC spec.uprUpdateFizickoLice
        @IDUcesnik, @Email, @Adresa, @IDMesto, @Ime, @Prezime;
END;
GO

CREATE PROCEDURE api_konferencija.UbaciPravnoLice
    @Email NVARCHAR(255),
    @Adresa NVARCHAR(100),
    @IDMesto INT,
    @Naziv NVARCHAR(35),
    @PIB VARCHAR(9)
WITH ENCRYPTION
AS
BEGIN
    EXEC spec.uprInsertPravnoLice
        @Email, @Adresa, @IDMesto, @Naziv, @PIB;
END;
GO

CREATE PROCEDURE api_konferencija.PromeniPravnoLice
    @IDUcesnik INT,
    @Email NVARCHAR(255),
    @Adresa NVARCHAR(100),
    @IDMesto INT,
    @Naziv NVARCHAR(35)
WITH ENCRYPTION
AS
BEGIN
    EXEC spec.uprUpdatePravnoLice
        @IDUcesnik, @Email, @Adresa, @IDMesto, @Naziv;
END;
GO

CREATE PROCEDURE api_konferencija.IzbaciUcesnika
    @IDUcesnik INT
WITH ENCRYPTION
AS
BEGIN
    EXEC spec.uprDeleteUcesnik @IDUcesnik;
END;
GO

CREATE PROCEDURE api_konferencija.UbaciPredavanje
    @Naziv NVARCHAR(50),
    @Datum DATE,
    @Vreme TIME,
    @IDSala INT
WITH ENCRYPTION
AS
BEGIN
    EXEC spec.uprInsertPredavanje @Naziv, @Datum, @Vreme, @IDSala;
END;
GO

CREATE PROCEDURE api_konferencija.PromeniPredavanje
    @ID INT,
    @Naziv NVARCHAR(50),
    @Datum DATE,
    @Vreme TIME,
    @IDSala INT
WITH ENCRYPTION
AS
BEGIN
    EXEC spec.uprUpdatePredavanje @ID, @Naziv, @Datum, @Vreme, @IDSala;
END;
GO

CREATE PROCEDURE api_konferencija.IzbaciPredavanje
    @ID INT
WITH ENCRYPTION
AS
BEGIN
    EXEC spec.uprDeletePredavanje @ID;
END;
GO

CREATE PROCEDURE api_konferencija.UbaciStavkuAgende
    @IDPredavanje INT,
    @Rb INT,
    @Vrsta NVARCHAR(20),
    @Trajanje INT
WITH ENCRYPTION
AS
BEGIN
    EXEC spec.uprInsertStavkaAgende @IDPredavanje, @Rb, @Vrsta, @Trajanje;
END;
GO

CREATE PROCEDURE api_konferencija.PromeniStavkuAgende
    @IDPredavanje INT,
    @Rb INT,
    @Vrsta NVARCHAR(20),
    @Trajanje INT
WITH ENCRYPTION
AS
BEGIN
    EXEC spec.uprUpdateStavkaAgende @IDPredavanje, @Rb, @Vrsta, @Trajanje;
END;
GO

CREATE PROCEDURE api_konferencija.IzbaciStavkuAgende
    @IDPredavanje INT,
    @Rb INT
WITH ENCRYPTION
AS
BEGIN
    EXEC spec.uprDeleteStavkaAgende @IDPredavanje, @Rb;
END;
GO

CREATE PROCEDURE api_konferencija.UbaciPrijavu
    @IDUcesnik INT,
    @IDPredavanje INT,
    @IDKarta INT,
    @Datum DATETIME
WITH ENCRYPTION
AS
BEGIN
    EXEC spec.uprInsertPrijava @IDUcesnik, @IDPredavanje, @IDKarta, @Datum;
END;
GO

CREATE PROCEDURE api_konferencija.IzbaciPrijavu
    @IDUcesnik INT,
    @IDPredavanje INT,
    @Datum DATETIME
WITH ENCRYPTION
AS
BEGIN
    EXEC spec.uprDeletePrijava @IDUcesnik, @IDPredavanje, @Datum;
END;
GO

-- =========================================================
-- ДЕМО ПОДАЦИ
-- =========================================================

EXEC api_konferencija.UbaciMesto 11000, N'Београд';
EXEC api_konferencija.UbaciMesto 21000, N'Нови Сад';
EXEC api_konferencija.UbaciMesto 18000, N'Ниш';
EXEC api_konferencija.UbaciMesto 34000, N'Крагујевац';
GO

EXEC api_konferencija.UbaciSalu N'Амфитеатар А1', 200;
EXEC api_konferencija.UbaciSalu N'Плава сала', 50;
EXEC api_konferencija.UbaciSalu N'Округли сто', 20;
GO

EXEC api_konferencija.UbaciKartu N'Стандардна', 1500.00;
EXEC api_konferencija.UbaciKartu N'VIP', 5000.00;
EXEC api_konferencija.UbaciKartu N'Пакет', 35000.00;
GO

EXEC api_konferencija.UbaciFizickoLice
    @Email = N'marko.markovic@gmail.com',
    @Adresa = N'Булевар краља Александра 15',
    @IDMesto = 1,
    @Ime = N'Марко',
    @Prezime = N'Марковић',
    @JMBG = '1207990712345';

EXEC api_konferencija.UbaciFizickoLice
    @Email = N'jelena.jovanovic@gmail.com',
    @Adresa = N'Јеврејска 8',
    @IDMesto = 2,
    @Ime = N'Јелена',
    @Prezime = N'Јовановић',
    @JMBG = '2305993712345';

EXEC api_konferencija.UbaciPravnoLice
    @Email = N'info@tehnosoft.rs',
    @Adresa = N'Војводе Степе 55',
    @IDMesto = 1,
    @Naziv = N'TehnoSoft',
    @PIB = '123456789';

EXEC api_konferencija.UbaciPravnoLice
    @Email = N'kontakt@datahub.rs',
    @Adresa = N'Змај Јовина 14',
    @IDMesto = 2,
    @Naziv = N'DataHub',
    @PIB = '987654321';
GO

EXEC api_konferencija.UbaciPredavanje
    @Naziv = N'Увод у SQL Server',
    @Datum = '2026-05-15',
    @Vreme = '10:00',
    @IDSala = 1;

EXEC api_konferencija.UbaciPredavanje
    @Naziv = N'Репозиторијуми података у пракси',
    @Datum = '2026-05-15',
    @Vreme = '12:00',
    @IDSala = 2;

EXEC api_konferencija.UbaciPredavanje
    @Naziv = N'Слојевита архитектура базе података',
    @Datum = '2026-05-16',
    @Vreme = '09:30',
    @IDSala = 1;
GO

EXEC api_konferencija.UbaciStavkuAgende 1, 1, N'Увод', 15;
EXEC api_konferencija.UbaciStavkuAgende 1, 2, N'Предавање', 60;
EXEC api_konferencija.UbaciStavkuAgende 1, 3, N'Закључак', 15;

EXEC api_konferencija.UbaciStavkuAgende 2, 1, N'Увод', 10;
EXEC api_konferencija.UbaciStavkuAgende 2, 2, N'Предавање', 50;
EXEC api_konferencija.UbaciStavkuAgende 2, 3, N'Пауза', 10;
EXEC api_konferencija.UbaciStavkuAgende 2, 4, N'Закључак', 10;

EXEC api_konferencija.UbaciStavkuAgende 3, 1, N'Увод', 20;
EXEC api_konferencija.UbaciStavkuAgende 3, 2, N'Предавање', 70;
EXEC api_konferencija.UbaciStavkuAgende 3, 3, N'Закључак', 20;
EXEC api_konferencija.UbaciStavkuAgende 3, 4, N'Дискусија', 15;
GO

EXEC api_konferencija.UbaciPrijavu 1, 1, 1, '2026-03-01T10:15:00';
EXEC api_konferencija.UbaciPrijavu 2, 1, 2, '2026-03-02T11:20:00';
EXEC api_konferencija.UbaciPrijavu 3, 2, 2, '2026-03-03T09:00:00';
EXEC api_konferencija.UbaciPrijavu 4, 3, 1, '2026-03-04T14:45:00';
GO

-- =========================================================
-- ТЕСТ ПРИКАЗИ
-- =========================================================

SELECT * FROM api_konferencija.UCESNIK;
GO
SELECT * FROM api_konferencija.PREDAVANJE;
GO
SELECT * FROM api_konferencija.STAVKA_AGENDE;
GO
SELECT * FROM api_konferencija.PRIJAVA;
GO

SELECT * FROM impl.tblUcesnikLog ORDER BY LogID;
GO
SELECT * FROM impl.tblPredavanjeLog ORDER BY LogID;
GO
SELECT * FROM impl.tblPrijavaLog ORDER BY LogID;
GO
SELECT * FROM impl.tblErrorLog ORDER BY LogID;
GO