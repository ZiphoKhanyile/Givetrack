-- GiveTrack database schema + seed data
-- Run this against (localdb)\MSSQLLocalDB (e.g. via SSMS or Visual Studio's SQL Server Object Explorer).
-- Safe to re-run: drops and recreates the database each time.

IF DB_ID('GiveTrackDb') IS NOT NULL
BEGIN
    ALTER DATABASE GiveTrackDb SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE GiveTrackDb;
END
GO

CREATE DATABASE GiveTrackDb;
GO

USE GiveTrackDb;
GO

CREATE TABLE Users (
    UserId          INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeNumber  NVARCHAR(20)  NOT NULL UNIQUE,
    Username        NVARCHAR(50)  NOT NULL UNIQUE,
    PasswordHash    NVARCHAR(200) NOT NULL,
    Role            NVARCHAR(10)  NOT NULL CHECK (Role IN ('Admin', 'Staff')),
    FullName        NVARCHAR(100) NOT NULL,
    Email           NVARCHAR(100) NOT NULL UNIQUE,
    Phone           NVARCHAR(20)  NOT NULL,
    IsActive        BIT           NOT NULL DEFAULT 1,
    CreatedAt       DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME()
);

CREATE TABLE Donors (
    DonorId         INT IDENTITY(1,1) PRIMARY KEY,
    Name            NVARCHAR(100) NOT NULL,
    ContactInfo     NVARCHAR(200) NULL,
    IsAnonymous     BIT           NOT NULL DEFAULT 0
);

CREATE TABLE Categories (
    CategoryId      INT IDENTITY(1,1) PRIMARY KEY,
    Name            NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE Items (
    ItemId              INT IDENTITY(1,1) PRIMARY KEY,
    Name                NVARCHAR(100) NOT NULL,
    CategoryId          INT NOT NULL FOREIGN KEY REFERENCES Categories(CategoryId),
    Unit                NVARCHAR(20) NOT NULL,
    CurrentStock        INT NOT NULL DEFAULT 0 CHECK (CurrentStock >= 0),
    LowStockThreshold   INT NOT NULL DEFAULT 0 CHECK (LowStockThreshold >= 0)
);

CREATE TABLE Donations (
    DonationId      INT IDENTITY(1,1) PRIMARY KEY,
    DonorId         INT NULL FOREIGN KEY REFERENCES Donors(DonorId),
    ItemId          INT NOT NULL FOREIGN KEY REFERENCES Items(ItemId),
    Quantity        INT NOT NULL CHECK (Quantity > 0),
    DonationDate    DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    LoggedByUserId  INT NOT NULL FOREIGN KEY REFERENCES Users(UserId)
);

CREATE TABLE Schools (
    SchoolId        INT IDENTITY(1,1) PRIMARY KEY,
    Name            NVARCHAR(100) NOT NULL UNIQUE,
    Address         NVARCHAR(200) NOT NULL,
    ContactInfo     NVARCHAR(200) NOT NULL
);

CREATE TABLE Distributions (
    DistributionId          INT IDENTITY(1,1) PRIMARY KEY,
    ItemId                  INT NOT NULL FOREIGN KEY REFERENCES Items(ItemId),
    Quantity                INT NOT NULL CHECK (Quantity > 0),
    SchoolId                INT NOT NULL FOREIGN KEY REFERENCES Schools(SchoolId),
    DistributionDate        DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    LoggedByUserId          INT NOT NULL FOREIGN KEY REFERENCES Users(UserId)
);
GO

-- ===== Seed data =====
-- Only an admin account is seeded — the app has no self-signup, so at least one
-- account has to exist to log in and create everything else from there.
-- Username: admin   Password: Admin123!
-- Change or delete this account (or add more) from User Management once you're in.
INSERT INTO Users (EmployeeNumber, Username, PasswordHash, Role, FullName, Email, Phone) VALUES
('EMP-0001', 'admin', '$2b$11$MYAawg3umqOh5BPDunT/zef2EQcKtmS4q.KrNLm41vhahYmjuXQrK', 'Admin', 'Admin User', 'admin@givetrack.local', '000-000-0000');

-- Starter catalog only — a standard set of school-uniform item TYPES so the
-- donation/distribution item pickers aren't empty on first run. All stock starts
-- at 0 (nothing has actually been donated yet); no donors, schools, donations,
-- or distributions are seeded. Rename, delete, or add to these from
-- Categories & Items at any time — donation logging can also add a new item
-- on the fly for anything not covered here.
INSERT INTO Categories (Name) VALUES ('Tops'), ('Bottoms'), ('Footwear');

INSERT INTO Items (Name, CategoryId, Unit, CurrentStock, LowStockThreshold) VALUES
('T-Shirt', 1, 'piece', 0, 5),
('Pants',   2, 'piece', 0, 5),
('Skirt',   2, 'piece', 0, 5),
('Shoes',   3, 'pair',  0, 5),
('Socks',   3, 'pair',  0, 5);
GO
