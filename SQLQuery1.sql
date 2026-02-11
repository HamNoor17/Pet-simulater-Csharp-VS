-- 1. Create the database
CREATE DATABASE PetSimulatorDB;


-- 2. Use the database
USE PetSimulatorDB;


-- 3. Create the Users table
CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(50) NOT NULL
);


-- 4. Create the Pets table (no ImagePath)
CREATE TABLE Pets (
    PetID INT IDENTITY(1,1) PRIMARY KEY,
    PetName NVARCHAR(50) NOT NULL
);


-- 5. Create the UserPets table
CREATE TABLE UserPets (
    UserPetID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT FOREIGN KEY REFERENCES Users(UserID),
    PetID INT FOREIGN KEY REFERENCES Pets(PetID),
    Happiness INT DEFAULT 50,
    Sadness INT DEFAULT 20,
    Hunger INT DEFAULT 30
);


-- 6. Insert pets into the Pets table
INSERT INTO Pets (PetName) VALUES 
('Beauty'),
('Berry'),
('Bibbidy'),
('Bloom'),
('Lily'),
('Macaron'),
('Matey'),
('Meadow'),
('Muffin'),
('Pumpkin'),
('Summer'),
('Teacup'),
('Treasure');
GO
ALTER TABLE Users
ADD Role VARCHAR(20) DEFAULT 'User';

UPDATE Users SET Role = 'Admin' WHERE Username = 'admin';

ALTER TABLE Users
ADD Role VARCHAR(50) DEFAULT 'User';

INSERT INTO Users (Username, Password, Role)
VALUES ('admin', 'admin123', 'Admin');

SELECT TOP 1 * FROM Users;

UPDATE Users
SET Role = 'Admin'
WHERE Username = 'admin';

SELECT OBJECT_NAME(object_id) AS ObjectName, definition
FROM sys.sql_modules
WHERE definition LIKE '%Role%';

SELECT OBJECT_NAME(object_id) AS TableName, name AS ConstraintName
FROM sys.default_constraints
WHERE parent_object_id = OBJECT_ID('Users');

SELECT name 
FROM sys.default_constraints 
WHERE parent_object_id = OBJECT_ID('Users');

ALTER TABLE Users DROP CONSTRAINT DF__Users__Role__36D11DD4;

SELECT * 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'Role';

SELECT name AS ConstraintName
FROM sys.default_constraints
WHERE parent_object_id = OBJECT_ID('Users') 
  AND COL_NAME(parent_object_id, parent_column_id) = 'Role';

  ALTER TABLE Users DROP CONSTRAINT ConstraintName;
  ALTER TABLE Users DROP COLUMN Role;

  SELECT * FROM Pets;

  DELETE FROM Pets
WHERE PetID >= 13;
