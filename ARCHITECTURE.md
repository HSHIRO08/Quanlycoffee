# 3-Layer Architecture Documentation

## Overview
This is a Cafe Management (Point of Sale) system built using a 3-layer architecture pattern in .NET Framework 4.7.2.

## Architecture Layers

### 1. Presentation Layer (UI)
- **Location**: `Form1.cs`, `Form1.Designer.cs`, and future forms
- **Responsibility**: User interface and user interaction
- **Components**: 
  - Windows Forms for Admin functions
  - Windows Forms for User (staff) functions

### 2. Business Logic Layer (BLL)
- **Location**: `BusinessLogic/` folder
- **Responsibility**: Business rules, validations, and workflow logic
- **Classes**:
  - `BanBLL.cs` - Table management logic
  - `DanhMucBLL.cs` - Category management logic
  - `DoUongBLL.cs` - Drink management logic
  - `HoaDonBLL.cs` - Invoice and order management logic
  - `ChiTietHoaDonBLL.cs` - Invoice detail management logic

### 3. Data Access Layer (DAL)
- **Location**: `DataAccess/` folder
- **Responsibility**: Database operations and data retrieval
- **Classes**:
  - `DataProvider.cs` - Core database connectivity
  - `BanDAO.cs` - Table data access
  - `DanhMucDAO.cs` - Category data access
  - `DoUongDAO.cs` - Drink data access
  - `HoaDonDAO.cs` - Invoice data access
  - `ChiTietHoaDonDAO.cs` - Invoice detail data access

### 4. Models
- **Location**: `Models/` folder
- **Responsibility**: Entity classes and data structure definitions
- **Classes**:
  - `Ban.cs` - Table entity
  - `DanhMuc.cs` - Category entity
  - `DoUong.cs` - Drink entity
  - `HoaDon.cs` - Invoice entity
  - `ChiTietHoaDon.cs` - Invoice detail entity

## Database Schema

### Tables
1. **Ban** - Cafe tables
   - MaBan (PK)
   - TenBan
   - TrangThai

2. **DanhMuc** - Drink categories
   - MaDM (PK)
   - TenDM

3. **DoUong** - Drinks
   - MaDoUong (PK)
   - TenDoUong
   - DonGia
   - MaDM (FK)

4. **HoaDon** - Invoices
   - MaHD (PK)
   - MaBan (FK)
   - NgayLap
   - TrangThaiThanhToan

5. **ChiTietHoaDon** - Invoice details
   - MaHD (FK)
   - MaDoUong (FK)
   - SoLuong
   - ThanhTien

## Features

### Admin Functions
- Manage tables (CRUD operations)
- Manage categories (CRUD operations)
- Manage drinks (CRUD operations)
- View order history
- View revenue reports

### User (Staff) Functions
- Create new orders
- Select tables
- Add drinks to orders
- Calculate totals
- Process payments
- Print invoices

## Data Flow

1. **Presentation Layer** ? User interacts with UI
2. **Business Logic Layer** ? Validates user input and applies business rules
3. **Data Access Layer** ? Executes database operations
4. **Models** ? Data is passed between layers using model classes

## Example Usage

```csharp
// Create a new order
HoaDonBLL hoaDonBLL = new HoaDonBLL();
int maHD = hoaDonBLL.CreateHoaDon(1);  // Create invoice for table 1

// Add drinks to order
hoaDonBLL.AddOrderItem(maHD, 1, 2);  // 2 cups of black coffee
hoaDonBLL.AddOrderItem(maHD, 4, 1);  // 1 cup of black tea

// Calculate total
decimal total = hoaDonBLL.GetTotalAmount(maHD);

// Process payment
hoaDonBLL.PaymentHoaDon(maHD);
```

## Connection String
Update the connection string in `App.config`:
```xml
<connectionStrings>
    <add name="CafeConnection" connectionString="Server=.;Database=QuanLyQuanCafe;User Id=sa;Password=;" />
</connectionStrings>
```

## Database Setup
1. Run the SQL script: `Database/QuanLyQuanCafe.sql` on your SQL Server
2. Update the connection string in `App.config`
3. Build and run the application

## Benefits of 3-Layer Architecture

1. **Separation of Concerns** - Each layer has a specific responsibility
2. **Maintainability** - Easy to modify one layer without affecting others
3. **Testability** - Each layer can be tested independently
4. **Reusability** - Business logic can be reused across different UIs
5. **Scalability** - Easy to add new features or modify existing ones
