CREATE DATABASE IF NOT EXISTS `testdb`;
USE `testdb`;

-- Struktur Tabel Users (Dari file Auth.cs) --
CREATE TABLE IF NOT EXISTS `Users` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `Username` VARCHAR(255) NOT NULL,
    `Password` VARCHAR(255) NOT NULL,
    `PasswordConfirmation` VARCHAR(255) NULL,
    `CreatedAt` VARCHAR(50) NULL,
    `UpdatedAt` VARCHAR(50) NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Struktur Tabel Products (Dari file Product.cs) --
CREATE TABLE IF NOT EXISTS `Products` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `Title` VARCHAR(255) NOT NULL,
    `Price` DECIMAL(18, 2) NOT NULL DEFAULT 0.00,
    `Description` TEXT NULL,
    `Category` VARCHAR(150) NULL,
    `Images` LONGTEXT NULL, /* Karena array list image akan dikonversi EF menjadi string JSON */
    `CreatedAt` VARCHAR(50) NULL,
    `CreatedBy` VARCHAR(150) NULL,
    `CreatedById` VARCHAR(50) NULL,
    `UpdatedAt` VARCHAR(50) NULL,
    `UpdatedBy` VARCHAR(150) NULL,
    `UpdatedById` VARCHAR(50) NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
