CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `ProductVersion` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK___EFMigrationsHistory` PRIMARY KEY (`MigrationId`)
) CHARACTER SET=utf8mb4;

START TRANSACTION;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    ALTER DATABASE CHARACTER SET utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE TABLE `Brands` (
        `BrandID` int NOT NULL AUTO_INCREMENT,
        `Description` longtext CHARACTER SET utf8mb4 NOT NULL,
        `BrandName` longtext CHARACTER SET utf8mb4 NOT NULL,
        `Image` longtext CHARACTER SET utf8mb4 NULL,
        `IsActive` tinyint(1) NOT NULL,
        CONSTRAINT `PK_Brands` PRIMARY KEY (`BrandID`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE TABLE `Categories` (
        `CategoryID` int NOT NULL AUTO_INCREMENT,
        `CategoryName` longtext CHARACTER SET utf8mb4 NOT NULL,
        `Description` longtext CHARACTER SET utf8mb4 NOT NULL,
        `Image` longtext CHARACTER SET utf8mb4 NULL,
        `Status` tinyint(1) NOT NULL,
        CONSTRAINT `PK_Categories` PRIMARY KEY (`CategoryID`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE TABLE `Customers` (
        `CustomerID` int NOT NULL AUTO_INCREMENT,
        `CustomerName` longtext CHARACTER SET utf8mb4 NOT NULL,
        `Phone` longtext CHARACTER SET utf8mb4 NOT NULL,
        `Address` longtext CHARACTER SET utf8mb4 NOT NULL,
        CONSTRAINT `PK_Customers` PRIMARY KEY (`CustomerID`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE TABLE `Promotions` (
        `PromotionID` int NOT NULL AUTO_INCREMENT,
        `PromotionName` longtext CHARACTER SET utf8mb4 NOT NULL,
        `DiscountType` longtext CHARACTER SET utf8mb4 NOT NULL,
        `DiscountValue` decimal(65,30) NULL,
        `BuyQty` int NULL,
        `FreeQty` int NULL,
        `StartDate` datetime(6) NOT NULL,
        `EndDate` datetime(6) NOT NULL,
        `IsActive` tinyint(1) NOT NULL,
        `ApplyTo` longtext CHARACTER SET utf8mb4 NOT NULL,
        CONSTRAINT `PK_Promotions` PRIMARY KEY (`PromotionID`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE TABLE `staffs` (
        `StaffID` int NOT NULL AUTO_INCREMENT,
        `StaffName` longtext CHARACTER SET utf8mb4 NULL,
        `Sex` longtext CHARACTER SET utf8mb4 NULL,
        `Email` longtext CHARACTER SET utf8mb4 NULL,
        `Phone` longtext CHARACTER SET utf8mb4 NULL,
        `Address` longtext CHARACTER SET utf8mb4 NULL,
        `Department` longtext CHARACTER SET utf8mb4 NULL,
        `Salary` decimal(65,30) NOT NULL,
        `HiredDate` datetime(6) NOT NULL,
        `Profile` longtext CHARACTER SET utf8mb4 NULL,
        `IsActive` tinyint(1) NOT NULL,
        CONSTRAINT `PK_staffs` PRIMARY KEY (`StaffID`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE TABLE `Users` (
        `UserID` int NOT NULL,
        `UserName` longtext CHARACTER SET utf8mb4 NULL,
        `Password` longtext CHARACTER SET utf8mb4 NULL,
        `Profile` longtext CHARACTER SET utf8mb4 NULL,
        `IsAdmin` tinyint(1) NOT NULL,
        `UserTime` datetime(6) NOT NULL,
        CONSTRAINT `PK_Users` PRIMARY KEY (`UserID`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE TABLE `Vendors` (
        `VendorID` int NOT NULL AUTO_INCREMENT,
        `VendorName` longtext CHARACTER SET utf8mb4 NOT NULL,
        `CompanyName` longtext CHARACTER SET utf8mb4 NOT NULL,
        `ContactNumber` longtext CHARACTER SET utf8mb4 NOT NULL,
        `Email` longtext CHARACTER SET utf8mb4 NOT NULL,
        `Address` longtext CHARACTER SET utf8mb4 NOT NULL,
        CONSTRAINT `PK_Vendors` PRIMARY KEY (`VendorID`)
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE TABLE `Products` (
        `ProductID` int NOT NULL AUTO_INCREMENT,
        `BrandID` int NOT NULL,
        `CategoryID` int NOT NULL,
        `BarcodeNumber` longtext CHARACTER SET utf8mb4 NULL,
        `ProductName` longtext CHARACTER SET utf8mb4 NOT NULL,
        `StockQuantity` decimal(65,30) NOT NULL,
        `Price` decimal(65,30) NOT NULL,
        `RetailPrice` decimal(65,30) NOT NULL,
        `WholesalePrice` decimal(65,30) NOT NULL,
        `StockUnit` longtext CHARACTER SET utf8mb4 NULL,
        `PackageUnit` longtext CHARACTER SET utf8mb4 NULL,
        `UnitsPerPackage` decimal(65,30) NOT NULL,
        `Unit` longtext CHARACTER SET utf8mb4 NULL,
        `Note` longtext CHARACTER SET utf8mb4 NULL,
        `Description` longtext CHARACTER SET utf8mb4 NULL,
        `ManufactureDate` datetime(6) NULL,
        `ExpiryDate` datetime(6) NULL,
        `Image` longtext CHARACTER SET utf8mb4 NULL,
        `IsActive` tinyint(1) NOT NULL,
        CONSTRAINT `PK_Products` PRIMARY KEY (`ProductID`),
        CONSTRAINT `FK_Products_Brands_BrandID` FOREIGN KEY (`BrandID`) REFERENCES `Brands` (`BrandID`) ON DELETE RESTRICT,
        CONSTRAINT `FK_Products_Categories_CategoryID` FOREIGN KEY (`CategoryID`) REFERENCES `Categories` (`CategoryID`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE TABLE `PromotionTargets` (
        `PromotionTargetID` int NOT NULL AUTO_INCREMENT,
        `PromotionID` int NOT NULL,
        `ItemID` int NULL,
        `CategoryID` int NULL,
        `BrandID` int NULL,
        CONSTRAINT `PK_PromotionTargets` PRIMARY KEY (`PromotionTargetID`),
        CONSTRAINT `FK_PromotionTargets_Promotions_PromotionID` FOREIGN KEY (`PromotionID`) REFERENCES `Promotions` (`PromotionID`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE TABLE `OpeningCashes` (
        `OpeningCashID` int NOT NULL AUTO_INCREMENT,
        `EmployeeID` int NULL,
        `OpenedAt` datetime(6) NOT NULL,
        `ClosedAt` datetime(6) NULL,
        `Notes` longtext CHARACTER SET utf8mb4 NULL,
        `OpenCashBy` longtext CHARACTER SET utf8mb4 NULL,
        CONSTRAINT `PK_OpeningCashes` PRIMARY KEY (`OpeningCashID`),
        CONSTRAINT `FK_OpeningCashes_staffs_EmployeeID` FOREIGN KEY (`EmployeeID`) REFERENCES `staffs` (`StaffID`) ON DELETE SET NULL
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE TABLE `Sale` (
        `SaleID` int NOT NULL AUTO_INCREMENT,
        `SaleDate` datetime(6) NOT NULL,
        `InvoiceNo` longtext CHARACTER SET utf8mb4 NULL,
        `CustomerID` int NOT NULL,
        `StuffID` int NOT NULL,
        `PaymenthDate` datetime(6) NOT NULL,
        `PaymentMethod` longtext CHARACTER SET utf8mb4 NULL,
        `IsPay` tinyint(1) NOT NULL,
        `Note` longtext CHARACTER SET utf8mb4 NULL,
        `IsDeleted` tinyint(1) NOT NULL,
        `DeletedAt` datetime(6) NULL,
        CONSTRAINT `PK_Sale` PRIMARY KEY (`SaleID`),
        CONSTRAINT `FK_Sale_Customers_CustomerID` FOREIGN KEY (`CustomerID`) REFERENCES `Customers` (`CustomerID`) ON DELETE CASCADE,
        CONSTRAINT `FK_Sale_staffs_StuffID` FOREIGN KEY (`StuffID`) REFERENCES `staffs` (`StaffID`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE TABLE `LoginSessions` (
        `LoginSessionID` int NOT NULL AUTO_INCREMENT,
        `UserID` int NOT NULL,
        `LoginTime` datetime(6) NOT NULL,
        `LogoutTime` datetime(6) NULL,
        `IpAddress` longtext CHARACTER SET utf8mb4 NULL,
        `Location` longtext CHARACTER SET utf8mb4 NULL,
        `MapUrl` longtext CHARACTER SET utf8mb4 NULL,
        `Device` longtext CHARACTER SET utf8mb4 NULL,
        `Latitude` double NULL,
        `Longitude` double NULL,
        `IsActive` tinyint(1) NOT NULL,
        `SessionToken` longtext CHARACTER SET utf8mb4 NULL,
        CONSTRAINT `PK_LoginSessions` PRIMARY KEY (`LoginSessionID`),
        CONSTRAINT `FK_LoginSessions_Users_UserID` FOREIGN KEY (`UserID`) REFERENCES `Users` (`UserID`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE TABLE `UserPermissions` (
        `UserPermissionID` int NOT NULL AUTO_INCREMENT,
        `UserID` int NOT NULL,
        `PermissionName` longtext CHARACTER SET utf8mb4 NULL,
        CONSTRAINT `PK_UserPermissions` PRIMARY KEY (`UserPermissionID`),
        CONSTRAINT `FK_UserPermissions_Users_UserID` FOREIGN KEY (`UserID`) REFERENCES `Users` (`UserID`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE TABLE `Purchases` (
        `PurchaseID` int NOT NULL AUTO_INCREMENT,
        `PurchaseDate` datetime(6) NOT NULL,
        `InvoiceNo` longtext CHARACTER SET utf8mb4 NOT NULL,
        `VendorID` int NOT NULL,
        `StaffID` int NOT NULL,
        `PaymenthDate` datetime(6) NOT NULL,
        `PaymentMethod` longtext CHARACTER SET utf8mb4 NULL,
        `IsPay` tinyint(1) NOT NULL,
        `Note` longtext CHARACTER SET utf8mb4 NULL,
        CONSTRAINT `PK_Purchases` PRIMARY KEY (`PurchaseID`),
        CONSTRAINT `FK_Purchases_Vendors_VendorID` FOREIGN KEY (`VendorID`) REFERENCES `Vendors` (`VendorID`) ON DELETE CASCADE,
        CONSTRAINT `FK_Purchases_staffs_StaffID` FOREIGN KEY (`StaffID`) REFERENCES `staffs` (`StaffID`) ON DELETE RESTRICT
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE TABLE `CashSessions` (
        `CashSessionID` int NOT NULL AUTO_INCREMENT,
        `OpeningCashID` int NOT NULL,
        `CloseBy` longtext CHARACTER SET utf8mb4 NULL,
        `TotalOrderCount` int NOT NULL,
        `TotalAmount` decimal(65,30) NOT NULL,
        `StartedAt` datetime(6) NOT NULL,
        `EndedAt` datetime(6) NULL,
        `IsClosed` tinyint(1) NOT NULL,
        `Notes` longtext CHARACTER SET utf8mb4 NULL,
        CONSTRAINT `PK_CashSessions` PRIMARY KEY (`CashSessionID`),
        CONSTRAINT `FK_CashSessions_OpeningCashes_OpeningCashID` FOREIGN KEY (`OpeningCashID`) REFERENCES `OpeningCashes` (`OpeningCashID`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE TABLE `SaleDetails` (
        `SaleDetailID` int NOT NULL AUTO_INCREMENT,
        `SaleID` int NOT NULL,
        `ProductID` int NOT NULL,
        `Quantity` decimal(65,30) NOT NULL,
        `Unit` longtext CHARACTER SET utf8mb4 NULL,
        `Discount` decimal(65,30) NOT NULL,
        `IsPromotion` tinyint(1) NOT NULL,
        `Description` longtext CHARACTER SET utf8mb4 NULL,
        `Price` decimal(65,30) NOT NULL,
        CONSTRAINT `PK_SaleDetails` PRIMARY KEY (`SaleDetailID`),
        CONSTRAINT `FK_SaleDetails_Products_ProductID` FOREIGN KEY (`ProductID`) REFERENCES `Products` (`ProductID`) ON DELETE CASCADE,
        CONSTRAINT `FK_SaleDetails_Sale_SaleID` FOREIGN KEY (`SaleID`) REFERENCES `Sale` (`SaleID`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE TABLE `LoginActivities` (
        `LoginActivityID` int NOT NULL AUTO_INCREMENT,
        `UserID` int NULL,
        `LoginSessionID` int NULL,
        `ActivityType` longtext CHARACTER SET utf8mb4 NULL,
        `Message` longtext CHARACTER SET utf8mb4 NULL,
        `IpAddress` longtext CHARACTER SET utf8mb4 NULL,
        `Device` longtext CHARACTER SET utf8mb4 NULL,
        `Location` longtext CHARACTER SET utf8mb4 NULL,
        `MapUrl` longtext CHARACTER SET utf8mb4 NULL,
        `ActivityTime` datetime(6) NOT NULL,
        CONSTRAINT `PK_LoginActivities` PRIMARY KEY (`LoginActivityID`),
        CONSTRAINT `FK_LoginActivities_LoginSessions_LoginSessionID` FOREIGN KEY (`LoginSessionID`) REFERENCES `LoginSessions` (`LoginSessionID`) ON DELETE SET NULL,
        CONSTRAINT `FK_LoginActivities_Users_UserID` FOREIGN KEY (`UserID`) REFERENCES `Users` (`UserID`) ON DELETE SET NULL
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE TABLE `PurchaseDetails` (
        `PurchaseDetailID` int NOT NULL AUTO_INCREMENT,
        `PurchaseID` int NOT NULL,
        `ProductID` int NOT NULL,
        `StockQuantity` decimal(65,30) NOT NULL,
        `Unit` longtext CHARACTER SET utf8mb4 NULL,
        `Price` decimal(65,30) NOT NULL,
        CONSTRAINT `PK_PurchaseDetails` PRIMARY KEY (`PurchaseDetailID`),
        CONSTRAINT `FK_PurchaseDetails_Products_ProductID` FOREIGN KEY (`ProductID`) REFERENCES `Products` (`ProductID`) ON DELETE CASCADE,
        CONSTRAINT `FK_PurchaseDetails_Purchases_PurchaseID` FOREIGN KEY (`PurchaseID`) REFERENCES `Purchases` (`PurchaseID`) ON DELETE CASCADE
    ) CHARACTER SET=utf8mb4;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE INDEX `IX_CashSessions_OpeningCashID` ON `CashSessions` (`OpeningCashID`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE INDEX `IX_LoginActivities_LoginSessionID` ON `LoginActivities` (`LoginSessionID`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE INDEX `IX_LoginActivities_UserID` ON `LoginActivities` (`UserID`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE INDEX `IX_LoginSessions_UserID` ON `LoginSessions` (`UserID`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE INDEX `IX_OpeningCashes_EmployeeID` ON `OpeningCashes` (`EmployeeID`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE INDEX `IX_Products_BrandID` ON `Products` (`BrandID`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE INDEX `IX_Products_CategoryID` ON `Products` (`CategoryID`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE INDEX `IX_PromotionTargets_PromotionID` ON `PromotionTargets` (`PromotionID`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE INDEX `IX_PurchaseDetails_ProductID` ON `PurchaseDetails` (`ProductID`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE INDEX `IX_PurchaseDetails_PurchaseID` ON `PurchaseDetails` (`PurchaseID`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE INDEX `IX_Purchases_StaffID` ON `Purchases` (`StaffID`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE INDEX `IX_Purchases_VendorID` ON `Purchases` (`VendorID`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE INDEX `IX_Sale_CustomerID` ON `Sale` (`CustomerID`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE INDEX `IX_Sale_StuffID` ON `Sale` (`StuffID`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE INDEX `IX_SaleDetails_ProductID` ON `SaleDetails` (`ProductID`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE INDEX `IX_SaleDetails_SaleID` ON `SaleDetails` (`SaleID`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    CREATE INDEX `IX_UserPermissions_UserID` ON `UserPermissions` (`UserID`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904121237_InitialDbspicesSchema') THEN

    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20260904121237_InitialDbspicesSchema', '8.0.5');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

COMMIT;

START TRANSACTION;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904122539_AddStaffUserForeignKey') THEN

    ALTER TABLE `Users` ADD CONSTRAINT `FK_Users_staffs_UserID` FOREIGN KEY (`UserID`) REFERENCES `staffs` (`StaffID`) ON DELETE RESTRICT;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904122539_AddStaffUserForeignKey') THEN

    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20260904122539_AddStaffUserForeignKey', '8.0.5');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

COMMIT;

START TRANSACTION;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904123309_RemoveUserLoginRelationships') THEN

    ALTER TABLE `LoginActivities` DROP FOREIGN KEY `FK_LoginActivities_Users_UserID`;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904123309_RemoveUserLoginRelationships') THEN

    ALTER TABLE `LoginSessions` DROP FOREIGN KEY `FK_LoginSessions_Users_UserID`;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904123309_RemoveUserLoginRelationships') THEN

    ALTER TABLE `LoginSessions` DROP INDEX `IX_LoginSessions_UserID`;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904123309_RemoveUserLoginRelationships') THEN

    ALTER TABLE `LoginActivities` DROP INDEX `IX_LoginActivities_UserID`;

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260904123309_RemoveUserLoginRelationships') THEN

    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20260904123309_RemoveUserLoginRelationships', '8.0.5');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

COMMIT;

START TRANSACTION;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260905074955_AddFlexibleProductUnits') THEN

    CREATE TABLE `ProductUnits` (
        `ProductUnitID` int NOT NULL AUTO_INCREMENT,
        `ProductID` int NOT NULL,
        `UnitName` varchar(100) NOT NULL,
        `ConversionToBaseUnit` decimal(65,30) NOT NULL,
        `RetailPrice` decimal(65,30) NOT NULL,
        `WholesalePrice` decimal(65,30) NOT NULL,
        `Barcode` longtext NULL,
        `IsDefaultSellingUnit` tinyint(1) NOT NULL,
        `IsActive` tinyint(1) NOT NULL,
        CONSTRAINT `PK_ProductUnits` PRIMARY KEY (`ProductUnitID`),
        CONSTRAINT `FK_ProductUnits_Products_ProductID` FOREIGN KEY (`ProductID`) REFERENCES `Products` (`ProductID`) ON DELETE CASCADE
    );

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260905074955_AddFlexibleProductUnits') THEN

    CREATE UNIQUE INDEX `IX_ProductUnits_ProductID_UnitName` ON `ProductUnits` (`ProductID`, `UnitName`);

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

DROP PROCEDURE IF EXISTS MigrationsScript;
DELIMITER //
CREATE PROCEDURE MigrationsScript()
BEGIN
    IF NOT EXISTS(SELECT 1 FROM `__EFMigrationsHistory` WHERE `MigrationId` = '20260905074955_AddFlexibleProductUnits') THEN

    INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
    VALUES ('20260905074955_AddFlexibleProductUnits', '8.0.5');

    END IF;
END //
DELIMITER ;
CALL MigrationsScript();
DROP PROCEDURE MigrationsScript;

CREATE TABLE IF NOT EXISTS `salarydetail` (
    `SalaryDetailID` int NOT NULL AUTO_INCREMENT,
    `uuid` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `EmployeeID` int NOT NULL,
    `Bonus` decimal(18,2) NOT NULL DEFAULT 0.00,
    `Month` int NOT NULL,
    `Year` int NOT NULL,
    `SalaryOfMonth` decimal(18,2) NOT NULL DEFAULT 0.00,
    `TotalSalary` decimal(18,2) NOT NULL DEFAULT 0.00,
    `Note` longtext CHARACTER SET utf8mb4 NULL,
    `CreatedDate` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `UpdatedDate` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
    CONSTRAINT `PK_salarydetail` PRIMARY KEY (`SalaryDetailID`),
    CONSTRAINT `FK_salarydetail_staffs_EmployeeID` FOREIGN KEY (`EmployeeID`) REFERENCES `staffs` (`StaffID`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

COMMIT;

