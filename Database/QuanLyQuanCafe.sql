-- =====================================================
-- Cafe Management System Database Script
-- Database: QuanLyQuanCafe
-- =====================================================

-- Create Database
IF EXISTS (SELECT * FROM sys.databases WHERE name = 'QuanLyQuanCafe')
    DROP DATABASE QuanLyQuanCafe
GO

CREATE DATABASE QuanLyQuanCafe
GO

USE QuanLyQuanCafe
GO

-- =====================================================
-- Create Tables
-- =====================================================

-- Table: Ban (Tables)
CREATE TABLE Ban (
    MaBan INT PRIMARY KEY IDENTITY(1,1),
    TenBan NVARCHAR(100) NOT NULL,
    TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Trống'  -- Trống hoặc Có khách
)
GO

-- Table: DanhMuc (Categories)
CREATE TABLE DanhMuc (
    MaDM INT PRIMARY KEY IDENTITY(1,1),
    TenDM NVARCHAR(100) NOT NULL
)
GO

-- Table: DoUong (Drinks)
CREATE TABLE DoUong (
    MaDoUong INT PRIMARY KEY IDENTITY(1,1),
    TenDoUong NVARCHAR(100) NOT NULL,
    DonGia DECIMAL(10, 2) NOT NULL,
    MaDM INT NOT NULL,
    FOREIGN KEY (MaDM) REFERENCES DanhMuc(MaDM)
)
GO

-- Table: HoaDon (Invoices)
CREATE TABLE HoaDon (
    MaHD INT PRIMARY KEY IDENTITY(1,1),
    MaBan INT NOT NULL,
    NgayLap DATETIME NOT NULL DEFAULT GETDATE(),
    TrangThaiThanhToan NVARCHAR(50) NOT NULL DEFAULT N'Chưa thanh toán',  
    -- Chưa thanh toán hoặc Đã thanh toán
    FOREIGN KEY (MaBan) REFERENCES Ban(MaBan)
)
GO

-- Table: ChiTietHoaDon (Invoice Details)
CREATE TABLE ChiTietHoaDon (
    MaHD INT NOT NULL,
    MaDoUong INT NOT NULL,
    SoLuong INT NOT NULL,
    ThanhTien DECIMAL(10, 2) NOT NULL,
    PRIMARY KEY (MaHD, MaDoUong),
    FOREIGN KEY (MaHD) REFERENCES HoaDon(MaHD),
    FOREIGN KEY (MaDoUong) REFERENCES DoUong(MaDoUong)
)
GO

-- =====================================================
-- Insert Sample Data
-- =====================================================

-- Insert Tables
INSERT INTO Ban (TenBan, TrangThai) VALUES
(N'Bàn 1', N'Trống'),
(N'Bàn 2', N'Trống'),
(N'Bàn 3', N'Có khách'),
(N'Bàn 4', N'Trống'),
(N'Bàn 5', N'Trống')
GO

-- Insert Categories
INSERT INTO DanhMuc (TenDM) VALUES
(N'Cà phê'),
(N'Trà'),
(N'Nước ép'),
(N'Bia')
GO

-- Insert Drinks
INSERT INTO DoUong (TenDoUong, DonGia, MaDM) VALUES
(N'Cà phê đen', 25000, 1),
(N'Cà phê sữa', 30000, 1),
(N'Cappuccino', 35000, 1),
(N'Trà đen', 20000, 2),
(N'Trà xanh', 20000, 2),
(N'Cam ép', 40000, 3),
(N'Dâu ép', 40000, 3),
(N'Bia Sài Gòn', 35000, 4),
(N'Bia Tiger', 35000, 4)
GO

-- Insert Sample Invoice
INSERT INTO HoaDon (MaBan, NgayLap, TrangThaiThanhToan) VALUES
(1, GETDATE(), N'Chưa thanh toán')
GO

-- Insert Sample Invoice Details
INSERT INTO ChiTietHoaDon (MaHD, MaDoUong, SoLuong, ThanhTien) VALUES
(1, 1, 2, 50000),
(1, 4, 1, 20000)
GO

-- =====================================================
-- Create Indexes
-- =====================================================

CREATE INDEX IX_DoUong_MaDM ON DoUong(MaDM)
GO

CREATE INDEX IX_HoaDon_MaBan ON HoaDon(MaBan)
GO

CREATE INDEX IX_HoaDon_NgayLap ON HoaDon(NgayLap)
GO

PRINT N'Database created successfully!'
