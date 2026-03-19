-- =========================================================
-- БАЗА ПОДАТАКА: КОНФЕРЕНЦИЈА
-- =========================================================
-- Предмет: Програмирање репозиторијума података
-- Наставник: проф. др. Саша Д. Лазаревић
-- Асистенти: Мср инж. Татјана Стојановић, асис.
--			  Дипл. инж. Кристина Јовановић, сар
-- Студенти: Огњен Лековски, Игор Баковић
-- Опис: SQL скрипта за креирање базе података система
--       за организацију конференције.
--
-- Скрипта садржи:
--   • креирање шема
--   • креирање табела
--   • примарне и стране кључеве
--   • ограничења (constraints)
--   • тригере
--   • view-ове
--
--  2026.
--  Београд, Вршац, Ивањица
-- =========================================================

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
-- СХЕМЕ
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
    ID              INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Naziv           NVARCHAR(50) NOT NULL,
    Datum           DATE NOT NULL,
    Vreme           TIME NOT NULL,
    IDSala          INT NOT NULL,
    UkupnoTrajanje  INT NULL,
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
    BrojKarte       INT IDENTITY(1,1) NOT NULL UNIQUE,
    VrstaKarte      NVARCHAR(20) NOT NULL,
    Datum           DATETIME NOT NULL,
    CONSTRAINT PK_tblPrijava PRIMARY KEY (IDUcesnik, IDPredavanje, Datum),
    CONSTRAINT FK_tblPrijava_tblUcesnik
        FOREIGN KEY (IDUcesnik) REFERENCES impl.tblUcesnik(ID),
    CONSTRAINT FK_tblPrijava_tblPredavanje
        FOREIGN KEY (IDPredavanje) REFERENCES impl.tblPredavanje(ID)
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
    Old_BrojKarte       INT NULL,
    New_BrojKarte       INT NULL,
    Old_VrstaKarte      NVARCHAR(20) NULL,
    New_VrstaKarte      NVARCHAR(20) NULL,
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
        SELECT 1 FROM inserted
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
        SELECT 1 FROM inserted
        WHERE Naziv LIKE N'%[^A-Za-zŠšĐđČčĆćŽžА-Яа-яЂђЈјЉљЊњЋћЏџ0-9 ]%'
    )
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60022, N'Назив сале сме да садржи само слова, цифре и размак.', 1;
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
        SELECT 1 FROM inserted
        WHERE Adresa LIKE N'%[^A-Za-zŠšĐđČčĆćŽžА-Яа-яЂђЈјЉљЊњЋћЏџ0-9 .,/-]%'
    )
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60024, N'Адреса садржи недозвољене знакове.', 1;
    END;

    INSERT INTO impl.tblUcesnikLog
        (ActionType, Old_ID, New_ID, Old_Email, New_Email,
         Old_Adresa, New_Adresa, Old_IDMesto, New_IDMesto)
    SELECT 'INS', NULL, i.ID, NULL, i.Email, NULL, i.Adresa, NULL, i.IDMesto
    FROM inserted i
    LEFT JOIN deleted d ON d.ID = i.ID
    WHERE d.ID IS NULL;

    INSERT INTO impl.tblUcesnikLog
        (ActionType, Old_ID, New_ID, Old_Email, New_Email,
         Old_Adresa, New_Adresa, Old_IDMesto, New_IDMesto)
    SELECT 'UPD', d.ID, i.ID, d.Email, i.Email, d.Adresa, i.Adresa, d.IDMesto, i.IDMesto
    FROM inserted i
    INNER JOIN deleted d ON d.ID = i.ID;

    INSERT INTO impl.tblUcesnikLog
        (ActionType, Old_ID, New_ID, Old_Email, New_Email,
         Old_Adresa, New_Adresa, Old_IDMesto, New_IDMesto)
    SELECT 'DEL', d.ID, NULL, d.Email, NULL, d.Adresa, NULL, d.IDMesto, NULL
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
        SELECT 1 FROM inserted
        WHERE LTRIM(RTRIM(Ime)) = N'' OR LTRIM(RTRIM(Prezime)) = N''
    )
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60027, N'Ime i prezime ne smeju biti prazni.', 1;
    END;

    IF EXISTS (
        SELECT 1 FROM inserted
        WHERE
            Ime LIKE N'%[^A-Za-zŠšĐđČčĆćŽžА-Яа-яЂђЈјЉљЊњЋћЏџ ]%'
            OR Prezime LIKE N'%[^A-Za-zŠšĐđČčĆćŽžА-Яа-яЂђЈјЉљЊњЋћЏџ ]%'
    )
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60008, N'Ime i prezime smeju da sadrze samo slova i razmak.', 1;
    END;

    IF EXISTS (
        SELECT 1 FROM inserted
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
        SELECT 1 FROM inserted
        WHERE LTRIM(RTRIM(Naziv)) = N''
    )
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60026, N'Назив правног лица не сме бити празан.', 1;
    END;

    IF EXISTS (
        SELECT 1 FROM inserted
        WHERE
            Naziv LIKE N'%[^A-Za-zŠšĐđČčĆćŽžА-Яа-яЂђЈјЉљЊњЋћЏџ0-9 ]%'
            OR (
                Naziv LIKE N'%[A-Za-zŠšĐđČčĆćŽž]%'
                AND Naziv LIKE N'%[А-Яа-яЂђЈјЉљЊњЋћЏџ]%'
            )
    )
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60010, N'Назив правног лица сме да садржи само словаједног писма, цифре и размак.', 1;
    END;

    IF EXISTS (
        SELECT 1 FROM inserted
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
        SELECT 1 FROM inserted
        WHERE Naziv LIKE N'%[^A-Za-zŠšĐđČčĆćŽžА-Яа-яЂђЈјЉљЊњЋћЏџ0-9 .#+-?!]%'
    )
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60025, N'Назив предавања садржи недозвољене знакове.', 1;
    END;

    INSERT INTO impl.tblPredavanjeLog
        (ActionType, Old_ID, New_ID, Old_Naziv, New_Naziv,
         Old_Datum, New_Datum, Old_Vreme, New_Vreme, Old_IDSala, New_IDSala)
    SELECT 'INS', NULL, i.ID, NULL, i.Naziv, NULL, i.Datum, NULL, i.Vreme, NULL, i.IDSala
    FROM inserted i
    LEFT JOIN deleted d ON d.ID = i.ID
    WHERE d.ID IS NULL;

    INSERT INTO impl.tblPredavanjeLog
        (ActionType, Old_ID, New_ID, Old_Naziv, New_Naziv,
         Old_Datum, New_Datum, Old_Vreme, New_Vreme, Old_IDSala, New_IDSala)
    SELECT 'UPD', d.ID, i.ID, d.Naziv, i.Naziv, d.Datum, i.Datum, d.Vreme, i.Vreme, d.IDSala, i.IDSala
    FROM inserted i
    INNER JOIN deleted d ON d.ID = i.ID;

    INSERT INTO impl.tblPredavanjeLog
        (ActionType, Old_ID, New_ID, Old_Naziv, New_Naziv,
         Old_Datum, New_Datum, Old_Vreme, New_Vreme, Old_IDSala, New_IDSala)
    SELECT 'DEL', d.ID, NULL, d.Naziv, NULL, d.Datum, NULL, d.Vreme, NULL, d.IDSala, NULL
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

    IF EXISTS (SELECT 1 FROM inserted WHERE VrstaKarte NOT IN (N'VIP', N'Стандардна', N'Пакет'))
    BEGIN
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW 60005, N'Неисправна врста карте. Дозвољене су: VIP, Стандардна и Пакет.', 1;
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
        (ActionType, Old_IDUcesnik, New_IDUcesnik, Old_IDPredavanje, New_IDPredavanje,
         Old_BrojKarte, New_BrojKarte, Old_VrstaKarte, New_VrstaKarte, Old_Datum, New_Datum)
    SELECT 'INS', NULL, i.IDUcesnik, NULL, i.IDPredavanje,
           NULL, i.BrojKarte, NULL, i.VrstaKarte, NULL, i.Datum
    FROM inserted i
    LEFT JOIN deleted d
        ON d.IDUcesnik = i.IDUcesnik AND d.IDPredavanje = i.IDPredavanje AND d.Datum = i.Datum
    WHERE d.IDUcesnik IS NULL;

    INSERT INTO impl.tblPrijavaLog
        (ActionType, Old_IDUcesnik, New_IDUcesnik, Old_IDPredavanje, New_IDPredavanje,
         Old_BrojKarte, New_BrojKarte, Old_VrstaKarte, New_VrstaKarte, Old_Datum, New_Datum)
    SELECT 'UPD', d.IDUcesnik, i.IDUcesnik, d.IDPredavanje, i.IDPredavanje,
           d.BrojKarte, i.BrojKarte, d.VrstaKarte, i.VrstaKarte, d.Datum, i.Datum
    FROM inserted i
    INNER JOIN deleted d
        ON d.IDUcesnik = i.IDUcesnik AND d.IDPredavanje = i.IDPredavanje AND d.Datum = i.Datum;

    INSERT INTO impl.tblPrijavaLog
        (ActionType, Old_IDUcesnik, New_IDUcesnik, Old_IDPredavanje, New_IDPredavanje,
         Old_BrojKarte, New_BrojKarte, Old_VrstaKarte, New_VrstaKarte, Old_Datum, New_Datum)
    SELECT 'DEL', d.IDUcesnik, NULL, d.IDPredavanje, NULL,
           d.BrojKarte, NULL, d.VrstaKarte, NULL, d.Datum, NULL
    FROM deleted d
    LEFT JOIN inserted i
        ON i.IDUcesnik = d.IDUcesnik AND i.IDPredavanje = d.IDPredavanje AND i.Datum = d.Datum
    WHERE i.IDUcesnik IS NULL;
END;
GO

-- =========================================================
-- IMPL ПОМОЋНЕ ПРОЦЕДУРЕ
-- =========================================================

-- -----------------------------------------------------
-- LogError уписује грешку у лог табелу.
-- Позива се из CATCH блокова свих spec процедура.
-- -----------------------------------------------------
CREATE PROCEDURE impl.uprLogError
    @ProcedureName NVARCHAR(128)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO impl.tblErrorLog(ErrorNumber, ErrorMessage, ProcedureName)
    VALUES (ERROR_NUMBER(), ERROR_MESSAGE(), @ProcedureName);
END;
GO

-- -----------------------------------------------------
-- CheckMestoExists провера да ли место постоји.
-- Позива се из spec.uprUpdateMesto и
-- impl.uprCheckMestoConstraints.
-- -----------------------------------------------------
CREATE PROCEDURE impl.uprCheckMestoExists
    @ID         INT,
    @CallerName NVARCHAR(128)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM impl.tblMesto WHERE ID = @ID)
    BEGIN
        EXEC impl.uprLogError @CallerName;
        THROW 60102, N'Место са прослеђеним идентификатором не постоји.', 1;
    END;
END;
GO

-- -----------------------------------------------------
-- CheckMestoConstraints провера структурног
-- интегритета при брисању места.
-- Позива се из spec.uprDeleteMesto.
-- -----------------------------------------------------
CREATE PROCEDURE impl.uprCheckMestoConstraints
    @ID         INT,
    @CallerName NVARCHAR(128)
AS
BEGIN
    SET NOCOUNT ON;
    EXEC impl.uprCheckMestoExists @ID, @CallerName;

    IF EXISTS (SELECT 1 FROM impl.tblUcesnik WHERE IDMesto = @ID)
    BEGIN
        EXEC impl.uprLogError @CallerName;
        THROW 60119, N'Постоје учесници који су везани за ово место. Прво обришите учеснике.', 1;
    END;
END;
GO

-- -----------------------------------------------------
-- CheckSalaExists провера да ли сала постоји.
-- Позива се из spec.uprUpdateSala и
-- impl.uprCheckSalaConstraints.
-- -----------------------------------------------------
CREATE PROCEDURE impl.uprCheckSalaExists
    @ID         INT,
    @CallerName NVARCHAR(128)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM impl.tblSala WHERE ID = @ID)
    BEGIN
        EXEC impl.uprLogError @CallerName;
        THROW 60104, N'Сала са прослеђеним идентификатором не постоји.', 1;
    END;
END;
GO

-- -----------------------------------------------------
-- CheckSalaConstraints провера структурног
-- интегритета при брисању сале.
-- Позива се из spec.uprDeleteSala.
-- -----------------------------------------------------
CREATE PROCEDURE impl.uprCheckSalaConstraints
    @ID         INT,
    @CallerName NVARCHAR(128)
AS
BEGIN
    SET NOCOUNT ON;
    EXEC impl.uprCheckSalaExists @ID, @CallerName;

    IF EXISTS (SELECT 1 FROM impl.tblPredavanje WHERE IDSala = @ID)
    BEGIN
        EXEC impl.uprLogError @CallerName;
        THROW 60120, N'У наведеној сали су већ заказана предавања. Није дозвољено брисање сале.', 1;
    END;
END;
GO

-- -----------------------------------------------------
-- CheckUcesnikExists провера да ли учесник постоји.
-- Позива се из spec.uprUpdateFizickoLice,
-- spec.uprUpdatePravnoLice и
-- impl.uprCheckUcesnikConstraints.
-- -----------------------------------------------------
CREATE PROCEDURE impl.uprCheckUcesnikExists
    @ID         INT,
    @CallerName NVARCHAR(128)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM impl.tblUcesnik WHERE ID = @ID)
    BEGIN
        EXEC impl.uprLogError @CallerName;
        THROW 60113, N'Учесник са прослеђеним идентификатором не постоји.', 1;
    END;
END;
GO

-- -----------------------------------------------------
-- CheckUcesnikConstraints провера структурног
-- интегритета при брисању учесника.
-- Позива се из spec.uprDeleteUcesnik.
-- -----------------------------------------------------
CREATE PROCEDURE impl.uprCheckUcesnikConstraints
    @ID         INT,
    @CallerName NVARCHAR(128)
AS
BEGIN
    SET NOCOUNT ON;
    EXEC impl.uprCheckUcesnikExists @ID, @CallerName;

    IF EXISTS (SELECT 1 FROM impl.tblPrijava WHERE IDUcesnik = @ID)
    BEGIN
        EXEC impl.uprLogError @CallerName;
        THROW 60121, N'Наведени учесник има активне пријаве за предавања. Није дозвољено брисање.', 1;
    END;
END;
GO

-- -----------------------------------------------------
-- CheckPredavanjeExists провера да ли предавање постоји.
-- Позива се из spec.uprUpdatePredavanje и
-- impl.uprCheckPredavanjeConstraints.
-- -----------------------------------------------------
CREATE PROCEDURE impl.uprCheckPredavanjeExists
    @ID         INT,
    @CallerName NVARCHAR(128)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM impl.tblPredavanje WHERE ID = @ID)
    BEGIN
        EXEC impl.uprLogError @CallerName;
        THROW 60115, N'Предавање са прослеђеним идентификатором не постоји.', 1;
    END;
END;
GO

-- -----------------------------------------------------
-- CheckPredavanjeConstraints провера структурног
-- интегритета при брисању предавања.
-- Позива се из spec.uprDeletePredavanje.
-- -----------------------------------------------------
CREATE PROCEDURE impl.uprCheckPredavanjeConstraints
    @ID         INT,
    @CallerName NVARCHAR(128)
AS
BEGIN
    SET NOCOUNT ON;
    EXEC impl.uprCheckPredavanjeExists @ID, @CallerName;

    IF EXISTS (SELECT 1 FROM impl.tblPrijava WHERE IDPredavanje = @ID)
    BEGIN
        EXEC impl.uprLogError @CallerName;
        THROW 60123, N'За ово предавање већ постоје пријављени учесници. Брисање је онемогућено.', 1;
    END;

    IF EXISTS (SELECT 1 FROM impl.tblStavkaAgende WHERE IDPredavanje = @ID)
        RAISERROR(N'Брисањем предавања аутоматски ће бити обрисане и све ставке његове агенде.', 10, 1);
END;
GO

-- -----------------------------------------------------
-- CheckStavkaAgendeExists провера да ли ставка постоји.
-- Позива се из spec.uprUpdateStavkaAgende и
-- spec.uprDeleteStavkaAgende.
-- -----------------------------------------------------
CREATE PROCEDURE impl.uprCheckStavkaAgendeExists
    @IDPredavanje   INT,
    @Rb             INT,
    @CallerName     NVARCHAR(128)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (
        SELECT 1 FROM impl.tblStavkaAgende
        WHERE IDPredavanje = @IDPredavanje AND Rb = @Rb
    )
    BEGIN
        EXEC impl.uprLogError @CallerName;
        THROW 60117, N'Ставка агенде са прослеђеним кључем не постоји.', 1;
    END;
END;
GO

-- -----------------------------------------------------
-- CheckPrijavaExists провера да ли пријава постоји.
-- Позива се из spec.uprDeletePrijava.
-- -----------------------------------------------------
CREATE PROCEDURE impl.uprCheckPrijavaExists
    @IDUcesnik      INT,
    @IDPredavanje   INT,
    @Datum          DATETIME,
    @CallerName     NVARCHAR(128)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (
        SELECT 1 FROM impl.tblPrijava
        WHERE IDUcesnik = @IDUcesnik
          AND IDPredavanje = @IDPredavanje
          AND Datum = @Datum
    )
    BEGIN
        EXEC impl.uprLogError @CallerName;
        THROW 60118, N'Пријава са прослеђеним кључем не постоји.', 1;
    END;
END;
GO

-- =========================================================
-- IMPL VIEW-ОВИ
-- =========================================================

CREATE VIEW impl.vwMesto
AS
SELECT m.ID, m.PTT, m.Naziv
FROM impl.tblMesto m;
GO

CREATE VIEW impl.vwSala
AS
SELECT s.ID, s.Naziv, s.Kapacitet
FROM impl.tblSala s;
GO

CREATE VIEW impl.vwUcesnik
AS
SELECT
    u.ID, u.Email, u.Adresa, u.IDMesto,
    m.PTT, m.Naziv AS NazivMesta,
    CASE
        WHEN fl.IDUcesnik IS NOT NULL THEN N'Физичко лице'
        WHEN pl.IDUcesnik IS NOT NULL THEN N'Правно лице'
        ELSE N'Непознато'
    END AS TipUcesnika,
    fl.Ime, fl.Prezime, fl.JMBG,
    pl.Naziv AS NazivPravnogLica, pl.PIB
FROM impl.tblUcesnik u
INNER JOIN impl.tblMesto m ON m.ID = u.IDMesto
LEFT JOIN impl.tblFizickoLice fl ON fl.IDUcesnik = u.ID
LEFT JOIN impl.tblPravnoLice pl ON pl.IDUcesnik = u.ID;
GO

CREATE VIEW impl.vwPredavanje
AS
SELECT
    p.ID, p.Naziv, p.Datum, p.Vreme, p.IDSala, p.UkupnoTrajanje,
    s.Naziv AS NazivSale, s.Kapacitet
FROM impl.tblPredavanje p
INNER JOIN impl.tblSala s ON s.ID = p.IDSala;
GO

CREATE VIEW impl.vwStavkaAgende
AS
SELECT
    sa.IDPredavanje, sa.Rb, sa.Vrsta, sa.Trajanje,
    p.Naziv AS NazivPredavanja
FROM impl.tblStavkaAgende sa
INNER JOIN impl.tblPredavanje p ON p.ID = sa.IDPredavanje;
GO

CREATE VIEW impl.vwPrijava
AS
SELECT
    pr.IDUcesnik, pr.IDPredavanje, pr.BrojKarte, pr.VrstaKarte, pr.Datum,
    u.Email,
    COALESCE(fl.Ime + N' ' + fl.Prezime, pl.Naziv) AS UcesnikNaziv,
    p.Naziv AS NazivPredavanja,
    p.Datum AS DatumPredavanja,
    p.Vreme AS VremePredavanja
FROM impl.tblPrijava pr
INNER JOIN impl.tblUcesnik u ON u.ID = pr.IDUcesnik
LEFT JOIN impl.tblFizickoLice fl ON fl.IDUcesnik = u.ID
LEFT JOIN impl.tblPravnoLice pl ON pl.IDUcesnik = u.ID
INNER JOIN impl.tblPredavanje p ON p.ID = pr.IDPredavanje;
GO

-- =========================================================
-- SPEC VIEW-ОВИ
-- =========================================================

CREATE VIEW spec.vw_MESTO
WITH ENCRYPTION
AS
SELECT [ID] = v.ID, [PTT] = v.PTT, [Naziv] = v.Naziv
FROM impl.vwMesto v;
GO

CREATE VIEW spec.vw_SALA
WITH ENCRYPTION
AS
SELECT [ID] = v.ID, [Naziv] = v.Naziv, [Kapacitet] = v.Kapacitet
FROM impl.vwSala v;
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
    [Капацитет сале]    = v.Kapacitet,
    [Укупно трајање]    = v.UkupnoTrajanje
FROM impl.vwPredavanje v;
GO

CREATE VIEW spec.vw_STAVKA_AGENDE
WITH ENCRYPTION
AS
SELECT
    [ID предавања]  = v.IDPredavanje,
    [Редни број]    = v.Rb,
    [Врста]         = v.Vrsta,
    [Трајање]       = v.Trajanje,
    [Предавање]     = v.NazivPredavanja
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
    [Број карте]        = v.BrojKarte,
    [Врста карте]       = v.VrstaKarte,
    [Датум пријаве]     = v.Datum
FROM impl.vwPrijava v;
GO

-- =========================================================
-- API VIEW-ОВИ
-- =========================================================

CREATE VIEW api_konferencija.MESTO WITH ENCRYPTION AS SELECT * FROM spec.vw_MESTO;
GO
CREATE VIEW api_konferencija.SALA WITH ENCRYPTION AS SELECT * FROM spec.vw_SALA;
GO
CREATE VIEW api_konferencija.UCESNIK WITH ENCRYPTION AS SELECT * FROM spec.vw_UCESNIK;
GO
CREATE VIEW api_konferencija.PREDAVANJE WITH ENCRYPTION AS SELECT * FROM spec.vw_PREDAVANJE;
GO
CREATE VIEW api_konferencija.STAVKA_AGENDE WITH ENCRYPTION AS SELECT * FROM spec.vw_STAVKA_AGENDE;
GO
CREATE VIEW api_konferencija.PRIJAVA WITH ENCRYPTION AS SELECT * FROM spec.vw_PRIJAVA;
GO

-- =========================================================
-- SPEC VALIDATE ПРОЦЕДУРЕ
-- =========================================================

CREATE PROCEDURE spec.upr_ValidateMesto
    @PTT INT, @Naziv NVARCHAR(30)
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    IF @PTT IS NULL OR @PTT < 10000 OR @PTT > 99999
        THROW 60029, N'ПТТ број мора имати 5 цифара.', 1;
    IF @Naziv IS NULL OR LTRIM(RTRIM(@Naziv)) = N''
        THROW 60002, N'Назив места не сме бити празан.', 1;
    IF @Naziv LIKE N'%[^A-Za-zŠšĐđČčĆćŽžА-Яа-яЂђЈјЉљЊњЋћЏџ ]%'
        THROW 60021, N'Назив места сме да садржи само слова и размак.', 1;
END;
GO

CREATE PROCEDURE spec.upr_ValidateSala
    @Naziv NVARCHAR(50), @Kapacitet INT
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    IF @Naziv IS NULL OR LTRIM(RTRIM(@Naziv)) = N''
        THROW 60004, N'Назив сале не сме бити празан.', 1;
    IF @Naziv LIKE N'%[^A-Za-zŠšĐđČčĆćŽžА-Яа-яЂђЈјЉљЊњЋћЏџ0-9 ]%'
        THROW 60022, N'Назив сале сме да садржи само слова, цифре и размак.', 1;
    IF @Kapacitet IS NULL OR @Kapacitet <= 0
        THROW 60003, N'Капацитет сале мора бити већи од нуле.', 1;
END;
GO

-- при ажурирању ЈМБГ се не мења зато се прослеђује NULL и провера ЈМБГ-а се прескаче
CREATE PROCEDURE spec.upr_ValidateFizickoLice
    @Email      NVARCHAR(255),
    @Adresa     NVARCHAR(100),
    @Ime        NVARCHAR(20),
    @Prezime    NVARCHAR(20),
    @JMBG       VARCHAR(13) = NULL
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    IF @Email IS NULL OR @Email NOT LIKE '%_@__%.__%'
        THROW 60007, N'Неисправан формат имејл адресе.', 1;
    IF @Adresa IS NULL OR LTRIM(RTRIM(@Adresa)) = N''
        THROW 60023, N'Адреса не сме бити празна.', 1;
    IF @Adresa LIKE N'%[^A-Za-zŠšĐđČčĆćŽžА-Яа-яЂђЈјЉљЊњЋћЏџ0-9 .,/-]%'
        THROW 60024, N'Адреса садржи недозвољене знакове.', 1;
    IF @Ime IS NULL OR LTRIM(RTRIM(@Ime)) = N''
        OR @Prezime IS NULL OR LTRIM(RTRIM(@Prezime)) = N''
        THROW 60027, N'Ime i prezime ne smeju biti prazni.', 1;
    IF @Ime LIKE N'%[^A-Za-zŠšĐđČčĆćŽžА-Яа-яЂђЈјЉљЊњЋћЏџ ]%'
        OR @Prezime LIKE N'%[^A-Za-zŠšĐđČčĆćŽžА-Яа-яЂђЈјЉљЊњЋћЏџ ]%'
        THROW 60008, N'Ime i prezime smeju da sadrze samo slova i razmak.', 1;
    IF @JMBG IS NOT NULL
    BEGIN
        IF LEN(@JMBG) <> 13 OR @JMBG LIKE '%[^0-9]%'
            THROW 60009, N'ЈМБГ мора имати тачно 13 цифара.', 1;
    END;
END;
GO

-- при ажурирању ПИБ се не мења зато се прослеђује се NULL и провера ПИБ се прескаче.
CREATE PROCEDURE spec.upr_ValidatePravnoLice
    @Email  NVARCHAR(255),
    @Adresa NVARCHAR(100),
    @Naziv  NVARCHAR(35),
    @PIB    VARCHAR(9) = NULL
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    IF @Email IS NULL OR @Email NOT LIKE '%_@__%.__%'
        THROW 60007, N'Неисправан формат имејл адресе.', 1;
    IF @Adresa IS NULL OR LTRIM(RTRIM(@Adresa)) = N''
        THROW 60023, N'Адреса не сме бити празна.', 1;
    IF @Adresa LIKE N'%[^A-Za-zŠšĐđČčĆćŽžА-Яа-яЂђЈјЉљЊњЋћЏџ0-9 .,/-]%'
        THROW 60024, N'Адреса садржи недозвољене знакове.', 1;
    IF @Naziv IS NULL OR LTRIM(RTRIM(@Naziv)) = N''
        THROW 60026, N'Назив правног лица не сме бити празан.', 1;
    IF @Naziv LIKE N'%[^A-Za-zŠšĐđČčĆćŽžА-Яа-яЂђЈјЉљЊњЋћЏџ0-9 ]%'
        OR (
            @Naziv LIKE N'%[A-Za-zŠšĐđČčĆćŽž]%'
            AND @Naziv LIKE N'%[А-Яа-яЂђЈјЉљЊњЋћЏџ]%'
        )
        THROW 60010, N'Назив правног лица сме да садржи само словаједног писма, цифре и размак.', 1;
    IF @PIB IS NOT NULL
    BEGIN
        IF LEN(@PIB) <> 9 OR @PIB LIKE '%[^0-9]%'
            THROW 60011, N'ПИБ мора имати тачно 9 цифара.', 1;
    END;
END;
GO

CREATE PROCEDURE spec.upr_ValidatePredavanje
    @Naziv NVARCHAR(50), @IDSala INT
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    IF @Naziv IS NULL OR LTRIM(RTRIM(@Naziv)) = N''
        THROW 60012, N'Назив предавања не сме бити празан.', 1;
    IF @Naziv LIKE N'%[^A-Za-zŠšĐđČčĆćŽžА-Яа-яЂђЈјЉљЊњЋћЏџШш0-9 .#+-?!]%'
        THROW 60025, N'Назив предавања садржи недозвољене знакове.', 1;
    IF NOT EXISTS (SELECT 1 FROM impl.tblSala WHERE ID = @IDSala)
        THROW 60122, N'Не постоји наведена сала у бази. Није могуће регистровати предавање.', 1;
END;
GO

CREATE PROCEDURE spec.upr_ValidateStavkaAgende
    @IDPredavanje INT, @Rb INT, @Vrsta NVARCHAR(20), @Trajanje INT
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM impl.tblPredavanje WHERE ID = @IDPredavanje)
        THROW 60122, N'Не постоји наведено предавање. Није могуће убацити ставку агенде.', 1;
    IF @Rb IS NULL OR @Rb <= 0
        THROW 60015, N'Редни број ставке агенде мора бити позитиван.', 1;
    IF @Vrsta NOT IN (N'Увод', N'Предавање', N'Пауза', N'Закључак', N'Дискусија')
        THROW 60013, N'Неисправна врста ставке агенде.', 1;
    IF @Trajanje IS NULL OR @Trajanje <= 0
        THROW 60014, N'Трајање ставке агенде мора бити веће од нуле.', 1;
END;
GO

CREATE PROCEDURE spec.upr_ValidatePrijava
    @IDUcesnik INT, @IDPredavanje INT, @VrstaKarte NVARCHAR(20)
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM impl.tblUcesnik WHERE ID = @IDUcesnik)
        THROW 60124, N'Не постоји наведени учесник. Није могуће креирати пријаву.', 1;
    IF NOT EXISTS (SELECT 1 FROM impl.tblPredavanje WHERE ID = @IDPredavanje)
        THROW 60125, N'Не постоји наведено предавање. Није могуће креирати пријаву.', 1;
    IF @VrstaKarte NOT IN (N'VIP', N'Стандардна', N'Пакет')
        THROW 60005, N'Неисправна врста карте. Дозвољене су: VIP, Стандардна и Пакет.', 1;
END;
GO

-- =========================================================
-- SPEC RECALCULATE ПРОЦЕДУРА
-- =========================================================

-- Ажурира UkupnoTrajanje у tblPredavanje.
-- Позива се из Insert, Update и Delete ставке агенде.
CREATE PROCEDURE spec.upr_RecalculateUkupnoTrajanje
    @IDPredavanje INT
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE impl.tblPredavanje
    SET UkupnoTrajanje = (
        SELECT SUM(Trajanje)
        FROM impl.tblStavkaAgende
        WHERE IDPredavanje = @IDPredavanje
    )
    WHERE ID = @IDPredavanje;
END;
GO

-- =========================================================
-- SPEC ГЛАВНЕ ПРОЦЕДУРЕ
-- =========================================================

-- -----------------------------------------------------
-- МЕСТО
-- -----------------------------------------------------
CREATE PROCEDURE spec.uprInsertMesto
    @PTT INT, @Naziv NVARCHAR(30)
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        EXEC spec.upr_ValidateMesto @PTT, @Naziv;
        INSERT INTO impl.tblMesto(PTT, Naziv) VALUES (@PTT, @Naziv);
    END TRY
    BEGIN CATCH
        EXEC impl.uprLogError N'spec.uprInsertMesto';
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE spec.uprUpdateMesto
    @ID INT, @PTT INT, @Naziv NVARCHAR(30)
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        EXEC spec.upr_ValidateMesto @PTT, @Naziv;
        EXEC impl.uprCheckMestoExists @ID, N'spec.uprUpdateMesto';
        UPDATE impl.tblMesto SET PTT = @PTT, Naziv = @Naziv WHERE ID = @ID;
    END TRY
    BEGIN CATCH
        EXEC impl.uprLogError N'spec.uprUpdateMesto';
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE spec.uprDeleteMesto
    @ID INT
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        EXEC impl.uprCheckMestoConstraints @ID, N'spec.uprDeleteMesto';
        DELETE FROM impl.tblMesto WHERE ID = @ID;
    END TRY
    BEGIN CATCH
        EXEC impl.uprLogError N'spec.uprDeleteMesto';
        THROW;
    END CATCH
END;
GO

-- -----------------------------------------------------
-- САЛА
-- -----------------------------------------------------
CREATE PROCEDURE spec.uprInsertSala
    @Naziv NVARCHAR(50), @Kapacitet INT
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        EXEC spec.upr_ValidateSala @Naziv, @Kapacitet;
        INSERT INTO impl.tblSala(Naziv, Kapacitet) VALUES (@Naziv, @Kapacitet);
    END TRY
    BEGIN CATCH
        EXEC impl.uprLogError N'spec.uprInsertSala';
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE spec.uprUpdateSala
    @ID INT, @Naziv NVARCHAR(50), @Kapacitet INT
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        EXEC spec.upr_ValidateSala @Naziv, @Kapacitet;
        EXEC impl.uprCheckSalaExists @ID, N'spec.uprUpdateSala';
        UPDATE impl.tblSala SET Naziv = @Naziv, Kapacitet = @Kapacitet WHERE ID = @ID;
    END TRY
    BEGIN CATCH
        EXEC impl.uprLogError N'spec.uprUpdateSala';
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE spec.uprDeleteSala
    @ID INT
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        EXEC impl.uprCheckSalaConstraints @ID, N'spec.uprDeleteSala';
        DELETE FROM impl.tblSala WHERE ID = @ID;
    END TRY
    BEGIN CATCH
        EXEC impl.uprLogError N'spec.uprDeleteSala';
        THROW;
    END CATCH
END;
GO

-- -----------------------------------------------------
-- ФИЗИЧКО ЛИЦЕ
-- -----------------------------------------------------
CREATE PROCEDURE spec.uprInsertFizickoLice
    @Email NVARCHAR(255), @Adresa NVARCHAR(100), @IDMesto INT,
    @Ime NVARCHAR(20), @Prezime NVARCHAR(20), @JMBG VARCHAR(13)
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        EXEC spec.upr_ValidateFizickoLice @Email, @Adresa, @Ime, @Prezime, @JMBG;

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
        EXEC impl.uprLogError N'spec.uprInsertFizickoLice';
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE spec.uprUpdateFizickoLice
    @IDUcesnik INT, @Email NVARCHAR(255), @Adresa NVARCHAR(100),
    @IDMesto INT, @Ime NVARCHAR(20), @Prezime NVARCHAR(20)
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        -- ЈМБГ се не мења при ажурирању, прослеђујемо NULL
        EXEC spec.upr_ValidateFizickoLice @Email, @Adresa, @Ime, @Prezime, NULL;
        EXEC impl.uprCheckUcesnikExists @IDUcesnik, N'spec.uprUpdateFizickoLice';

        UPDATE impl.tblUcesnik
        SET Email = @Email, Adresa = @Adresa, IDMesto = @IDMesto
        WHERE ID = @IDUcesnik;

        UPDATE impl.tblFizickoLice
        SET Ime = @Ime, Prezime = @Prezime
        WHERE IDUcesnik = @IDUcesnik;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        EXEC impl.uprLogError N'spec.uprUpdateFizickoLice';
        THROW;
    END CATCH
END;
GO

-- -----------------------------------------------------
-- ПРАВНО ЛИЦЕ
-- -----------------------------------------------------
CREATE PROCEDURE spec.uprInsertPravnoLice
    @Email NVARCHAR(255), @Adresa NVARCHAR(100), @IDMesto INT,
    @Naziv NVARCHAR(35), @PIB VARCHAR(9)
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        EXEC spec.upr_ValidatePravnoLice @Email, @Adresa, @Naziv, @PIB;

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
        EXEC impl.uprLogError N'spec.uprInsertPravnoLice';
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE spec.uprUpdatePravnoLice
    @IDUcesnik INT, @Email NVARCHAR(255), @Adresa NVARCHAR(100),
    @IDMesto INT, @Naziv NVARCHAR(35)
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        -- ПИБ се не мења при ажурирању, прослеђујемо NULL
        EXEC spec.upr_ValidatePravnoLice @Email, @Adresa, @Naziv, NULL;
        EXEC impl.uprCheckUcesnikExists @IDUcesnik, N'spec.uprUpdatePravnoLice';

        UPDATE impl.tblUcesnik
        SET Email = @Email, Adresa = @Adresa, IDMesto = @IDMesto
        WHERE ID = @IDUcesnik;

        UPDATE impl.tblPravnoLice
        SET Naziv = @Naziv
        WHERE IDUcesnik = @IDUcesnik;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        EXEC impl.uprLogError N'spec.uprUpdatePravnoLice';
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE spec.uprDeleteUcesnik
    @IDUcesnik INT
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        EXEC impl.uprCheckUcesnikConstraints @IDUcesnik, N'spec.uprDeleteUcesnik';
        DELETE FROM impl.tblUcesnik WHERE ID = @IDUcesnik;
    END TRY
    BEGIN CATCH
        EXEC impl.uprLogError N'spec.uprDeleteUcesnik';
        THROW;
    END CATCH
END;
GO

-- -----------------------------------------------------
-- ПРЕДАВАЊЕ
-- -----------------------------------------------------
CREATE PROCEDURE spec.uprInsertPredavanje
    @Naziv NVARCHAR(50), @Datum DATE, @Vreme TIME, @IDSala INT
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        EXEC spec.upr_ValidatePredavanje @Naziv, @IDSala;
        INSERT INTO impl.tblPredavanje(Naziv, Datum, Vreme, IDSala)
        VALUES (@Naziv, @Datum, @Vreme, @IDSala);
    END TRY
    BEGIN CATCH
        EXEC impl.uprLogError N'spec.uprInsertPredavanje';
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE spec.uprUpdatePredavanje
    @ID INT, @Naziv NVARCHAR(50), @Datum DATE, @Vreme TIME, @IDSala INT
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        EXEC spec.upr_ValidatePredavanje @Naziv, @IDSala;
        EXEC impl.uprCheckPredavanjeExists @ID, N'spec.uprUpdatePredavanje';
        UPDATE impl.tblPredavanje
        SET Naziv = @Naziv, Datum = @Datum, Vreme = @Vreme, IDSala = @IDSala
        WHERE ID = @ID;
    END TRY
    BEGIN CATCH
        EXEC impl.uprLogError N'spec.uprUpdatePredavanje';
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE spec.uprDeletePredavanje
    @ID INT
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        EXEC impl.uprCheckPredavanjeConstraints @ID, N'spec.uprDeletePredavanje';
        DELETE FROM impl.tblPredavanje WHERE ID = @ID;
    END TRY
    BEGIN CATCH
        EXEC impl.uprLogError N'spec.uprDeletePredavanje';
        THROW;
    END CATCH
END;
GO

-- -----------------------------------------------------
-- СТАВКА АГЕНДЕ
-- -----------------------------------------------------
CREATE PROCEDURE spec.uprInsertStavkaAgende
    @IDPredavanje INT, @Rb INT, @Vrsta NVARCHAR(20), @Trajanje INT
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        EXEC spec.upr_ValidateStavkaAgende @IDPredavanje, @Rb, @Vrsta, @Trajanje;

        INSERT INTO impl.tblStavkaAgende(IDPredavanje, Rb, Vrsta, Trajanje)
        VALUES (@IDPredavanje, @Rb, @Vrsta, @Trajanje);

        EXEC spec.upr_RecalculateUkupnoTrajanje @IDPredavanje;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        EXEC impl.uprLogError N'spec.uprInsertStavkaAgende';
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE spec.uprUpdateStavkaAgende
    @IDPredavanje INT, @Rb INT, @Vrsta NVARCHAR(20), @Trajanje INT
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        EXEC spec.upr_ValidateStavkaAgende @IDPredavanje, @Rb, @Vrsta, @Trajanje;
        EXEC impl.uprCheckStavkaAgendeExists @IDPredavanje, @Rb, N'spec.uprUpdateStavkaAgende';

        UPDATE impl.tblStavkaAgende
        SET Vrsta = @Vrsta, Trajanje = @Trajanje
        WHERE IDPredavanje = @IDPredavanje AND Rb = @Rb;

        EXEC spec.upr_RecalculateUkupnoTrajanje @IDPredavanje;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        EXEC impl.uprLogError N'spec.uprUpdateStavkaAgende';
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE spec.uprDeleteStavkaAgende
    @IDPredavanje INT, @Rb INT
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        EXEC impl.uprCheckStavkaAgendeExists @IDPredavanje, @Rb, N'spec.uprDeleteStavkaAgende';

        DELETE FROM impl.tblStavkaAgende
        WHERE IDPredavanje = @IDPredavanje AND Rb = @Rb;

        EXEC spec.upr_RecalculateUkupnoTrajanje @IDPredavanje;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        EXEC impl.uprLogError N'spec.uprDeleteStavkaAgende';
        THROW;
    END CATCH
END;
GO

-- -----------------------------------------------------
-- ПРИЈАВА
-- -----------------------------------------------------
CREATE PROCEDURE spec.uprInsertPrijava
    @IDUcesnik INT, @IDPredavanje INT, @VrstaKarte NVARCHAR(20), @Datum DATETIME
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        EXEC spec.upr_ValidatePrijava @IDUcesnik, @IDPredavanje, @VrstaKarte;
        INSERT INTO impl.tblPrijava(IDUcesnik, IDPredavanje, VrstaKarte, Datum)
        VALUES (@IDUcesnik, @IDPredavanje, @VrstaKarte, @Datum);
    END TRY
    BEGIN CATCH
        EXEC impl.uprLogError N'spec.uprInsertPrijava';
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE spec.uprDeletePrijava
    @IDUcesnik INT, @IDPredavanje INT, @Datum DATETIME
WITH ENCRYPTION
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        EXEC impl.uprCheckPrijavaExists @IDUcesnik, @IDPredavanje, @Datum, N'spec.uprDeletePrijava';
        DELETE FROM impl.tblPrijava
        WHERE IDUcesnik = @IDUcesnik AND IDPredavanje = @IDPredavanje AND Datum = @Datum;
    END TRY
    BEGIN CATCH
        EXEC impl.uprLogError N'spec.uprDeletePrijava';
        THROW;
    END CATCH
END;
GO

-- =========================================================
-- API ПРОЦЕДУРЕ
-- =========================================================

CREATE PROCEDURE api_konferencija.UbaciMesto
    @PTT INT, @Naziv NVARCHAR(30)
WITH ENCRYPTION AS BEGIN EXEC spec.uprInsertMesto @PTT, @Naziv; END;
GO

CREATE PROCEDURE api_konferencija.PromeniMesto
    @ID INT, @PTT INT, @Naziv NVARCHAR(30)
WITH ENCRYPTION AS BEGIN EXEC spec.uprUpdateMesto @ID, @PTT, @Naziv; END;
GO

CREATE PROCEDURE api_konferencija.IzbaciMesto
    @ID INT
WITH ENCRYPTION AS BEGIN EXEC spec.uprDeleteMesto @ID; END;
GO

CREATE PROCEDURE api_konferencija.UbaciSalu
    @Naziv NVARCHAR(50), @Kapacitet INT
WITH ENCRYPTION AS BEGIN EXEC spec.uprInsertSala @Naziv, @Kapacitet; END;
GO

CREATE PROCEDURE api_konferencija.PromeniSalu
    @ID INT, @Naziv NVARCHAR(50), @Kapacitet INT
WITH ENCRYPTION AS BEGIN EXEC spec.uprUpdateSala @ID, @Naziv, @Kapacitet; END;
GO

CREATE PROCEDURE api_konferencija.IzbaciSalu
    @ID INT
WITH ENCRYPTION AS BEGIN EXEC spec.uprDeleteSala @ID; END;
GO

CREATE PROCEDURE api_konferencija.UbaciFizickoLice
    @Email NVARCHAR(255), @Adresa NVARCHAR(100), @IDMesto INT,
    @Ime NVARCHAR(20), @Prezime NVARCHAR(20), @JMBG VARCHAR(13)
WITH ENCRYPTION AS BEGIN
    EXEC spec.uprInsertFizickoLice @Email, @Adresa, @IDMesto, @Ime, @Prezime, @JMBG;
END;
GO

CREATE PROCEDURE api_konferencija.PromeniFizickoLice
    @IDUcesnik INT, @Email NVARCHAR(255), @Adresa NVARCHAR(100),
    @IDMesto INT, @Ime NVARCHAR(20), @Prezime NVARCHAR(20)
WITH ENCRYPTION AS BEGIN
    EXEC spec.uprUpdateFizickoLice @IDUcesnik, @Email, @Adresa, @IDMesto, @Ime, @Prezime;
END;
GO

CREATE PROCEDURE api_konferencija.UbaciPravnoLice
    @Email NVARCHAR(255), @Adresa NVARCHAR(100), @IDMesto INT,
    @Naziv NVARCHAR(35), @PIB VARCHAR(9)
WITH ENCRYPTION AS BEGIN
    EXEC spec.uprInsertPravnoLice @Email, @Adresa, @IDMesto, @Naziv, @PIB;
END;
GO

CREATE PROCEDURE api_konferencija.PromeniPravnoLice
    @IDUcesnik INT, @Email NVARCHAR(255), @Adresa NVARCHAR(100),
    @IDMesto INT, @Naziv NVARCHAR(35)
WITH ENCRYPTION AS BEGIN
    EXEC spec.uprUpdatePravnoLice @IDUcesnik, @Email, @Adresa, @IDMesto, @Naziv;
END;
GO

CREATE PROCEDURE api_konferencija.IzbaciUcesnika
    @IDUcesnik INT
WITH ENCRYPTION AS BEGIN EXEC spec.uprDeleteUcesnik @IDUcesnik; END;
GO

CREATE PROCEDURE api_konferencija.UbaciPredavanje
    @Naziv NVARCHAR(50), @Datum DATE, @Vreme TIME, @IDSala INT
WITH ENCRYPTION AS BEGIN
    EXEC spec.uprInsertPredavanje @Naziv, @Datum, @Vreme, @IDSala;
END;
GO

CREATE PROCEDURE api_konferencija.PromeniPredavanje
    @ID INT, @Naziv NVARCHAR(50), @Datum DATE, @Vreme TIME, @IDSala INT
WITH ENCRYPTION AS BEGIN
    EXEC spec.uprUpdatePredavanje @ID, @Naziv, @Datum, @Vreme, @IDSala;
END;
GO

CREATE PROCEDURE api_konferencija.IzbaciPredavanje
    @ID INT
WITH ENCRYPTION AS BEGIN EXEC spec.uprDeletePredavanje @ID; END;
GO

CREATE PROCEDURE api_konferencija.UbaciStavkuAgende
    @IDPredavanje INT, @Rb INT, @Vrsta NVARCHAR(20), @Trajanje INT
WITH ENCRYPTION AS BEGIN
    EXEC spec.uprInsertStavkaAgende @IDPredavanje, @Rb, @Vrsta, @Trajanje;
END;
GO

CREATE PROCEDURE api_konferencija.PromeniStavkuAgende
    @IDPredavanje INT, @Rb INT, @Vrsta NVARCHAR(20), @Trajanje INT
WITH ENCRYPTION AS BEGIN
    EXEC spec.uprUpdateStavkaAgende @IDPredavanje, @Rb, @Vrsta, @Trajanje;
END;
GO

CREATE PROCEDURE api_konferencija.IzbaciStavkuAgende
    @IDPredavanje INT, @Rb INT
WITH ENCRYPTION AS BEGIN
    EXEC spec.uprDeleteStavkaAgende @IDPredavanje, @Rb;
END;
GO

CREATE PROCEDURE api_konferencija.UbaciPrijavu
    @IDUcesnik INT, @IDPredavanje INT, @VrstaKarte NVARCHAR(20), @Datum DATETIME
WITH ENCRYPTION AS BEGIN
    EXEC spec.uprInsertPrijava @IDUcesnik, @IDPredavanje, @VrstaKarte, @Datum;
END;
GO

CREATE PROCEDURE api_konferencija.IzbaciPrijavu
    @IDUcesnik INT, @IDPredavanje INT, @Datum DATETIME
WITH ENCRYPTION AS BEGIN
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

EXEC api_konferencija.UbaciFizickoLice
    @Email = N'marko.markovic@gmail.com', @Adresa = N'Булевар краља Александра 15',
    @IDMesto = 1, @Ime = N'Марко', @Prezime = N'Марковић', @JMBG = '1207990712345';

EXEC api_konferencija.UbaciFizickoLice
    @Email = N'jelena.jovanovic@gmail.com', @Adresa = N'Јеврејска 8',
    @IDMesto = 2, @Ime = N'Јелена', @Prezime = N'Јовановић', @JMBG = '2305993712345';

EXEC api_konferencija.UbaciPravnoLice
    @Email = N'info@tehnosoft.rs', @Adresa = N'Војводе Степе 55',
    @IDMesto = 1, @Naziv = N'TehnoSoft', @PIB = '123456789';

EXEC api_konferencija.UbaciPravnoLice
    @Email = N'kontakt@datahub.rs', @Adresa = N'Змај Јовина 14',
    @IDMesto = 2, @Naziv = N'DataHub', @PIB = '987654321';
GO

EXEC api_konferencija.UbaciPredavanje
    @Naziv = N'Увод у SQL Server', @Datum = '2026-05-15', @Vreme = '10:00', @IDSala = 1;
EXEC api_konferencija.UbaciPredavanje
    @Naziv = N'Репозиторијуми података у пракси', @Datum = '2026-05-15', @Vreme = '12:00', @IDSala = 2;
EXEC api_konferencija.UbaciPredavanje
    @Naziv = N'Слојевита архитектура базе података', @Datum = '2026-05-16', @Vreme = '09:30', @IDSala = 1;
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

EXEC api_konferencija.UbaciPrijavu 1, 1, N'Стандардна', '2026-03-01T10:15:00';
EXEC api_konferencija.UbaciPrijavu 2, 1, N'VIP',        '2026-03-02T11:20:00';
EXEC api_konferencija.UbaciPrijavu 3, 2, N'VIP',        '2026-03-03T09:00:00';
EXEC api_konferencija.UbaciPrijavu 4, 3, N'Стандардна', '2026-03-04T14:45:00';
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

SELECT * FROM impl.tblUcesnikLog    ORDER BY LogID;
GO
SELECT * FROM impl.tblPredavanjeLog ORDER BY LogID;
GO
SELECT * FROM impl.tblPrijavaLog    ORDER BY LogID;
GO
SELECT * FROM impl.tblErrorLog      ORDER BY LogID;
GO