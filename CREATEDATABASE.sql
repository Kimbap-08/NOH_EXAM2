CREATE DATABASE ClinicDeviceDB;
GO

USE ClinicDeviceDB;
GO

CREATE TABLE dbo.MedicalDevices
(
    DeviceID NVARCHAR(50) NOT NULL PRIMARY KEY,
    DeviceName NVARCHAR(100) NOT NULL,
    BatteryLife INT NOT NULL,
    WardNumber INT NOT NULL,
    DeviceType NVARCHAR(30) NOT NULL,
    SpecialAttribute NVARCHAR(50) NULL
);
GO