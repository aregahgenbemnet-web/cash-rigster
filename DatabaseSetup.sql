-- ============================================================
--  CASH REGISTER SYSTEM - DATABASE SETUP
--  Step 1: Run this first (just these 2 lines)
--  CREATE DATABASE CR1;
--  GO
--  Step 2: Then run everything below
-- ============================================================

CREATE DATABASE CR1;
GO

USE CR1;
GO

-- Employees Table
CREATE TABLE Employees (
    EmployeeID   INT          PRIMARY KEY IDENTITY(1,1),
    Username     NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(50) NOT NULL
);
GO

-- Items Table
CREATE TABLE Items (
    ItemID   INT            PRIMARY KEY IDENTITY(1,1),
    ItemName NVARCHAR(100)  NOT NULL,
    Price    DECIMAL(10,2)  NOT NULL,
    Quantity INT            NOT NULL DEFAULT 0
);
GO

-- Transactions Table
CREATE TABLE Transactions (
    TransactionID   INT            PRIMARY KEY IDENTITY(1,1),
    ItemID          INT,
    ItemName        NVARCHAR(100),
    Price           DECIMAL(10,2),
    Quantity        INT,
    Total           DECIMAL(10,2),
    TransactionDate DATETIME       DEFAULT GETDATE()
);
GO

-- Sample Employees
INSERT INTO Employees (Username, PasswordHash) VALUES
('bemnet',  '1234'),
('cashier', 'pass123'),
('test',    'test123');
GO

-- Sample Items
INSERT INTO Items (ItemName, Price, Quantity) VALUES
('Coca Cola',   2.50, 100),
('Pepsi',       2.00, 100),
('Chips',       1.50, 100),
('Headphones', 25.00,  50),
('Water',       1.00, 200);
GO
