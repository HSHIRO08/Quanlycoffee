# H??ng d?n Thi?t k? WinForm và UserControl

## T?ng quan Giao di?n

H? th?ng Qu?n lý Quán Cafe ???c thi?t k? v?i các Form và UserControl sau:

### 1. LoginForm
**M?c ?ích**: Form ??ng nh?p cho Admin và User (nhân viên)
- Nh?p tên ??ng nh?p và m?t kh?u
- Ch?n vai trò (Admin ho?c User)
- D?n t?i MainForm sau khi ??ng nh?p thành công

### 2. MainForm
**M?c ?ích**: Form chính c?a ?ng d?ng
- Menu bar v?i các l?a ch?n khác nhau tùy theo vai trò
- Dashboard chính
- ?i?u h??ng ??n các ch?c n?ng khác nhau

**C?u trúc Menu**:
- **T?p**
  - ??ng xu?t
  - Thoát
  
- **Qu?n lý** (Ch? hi?n th? cho Admin)
  - Qu?n lý Bàn
  - Qu?n lý Danh m?c
  - Qu?n lý ?? u?ng
  - Qu?n lý Hóa ??n
  
- **Bán hàng** (Ch? hi?n th? cho User/Nhân viên)
  - T?o Order m?i
  - Xem Orders
  
- **Tr? giúp**
  - V? ch??ng trình

### 3. AdminForm
**M?c ?ích**: Form ch?a các UserControl qu?n lý
- T?i UserControl t??ng ?ng d?a trên lo?i qu?n lý
- H? tr? qu?n lý: Ban, DanhMuc, DoUong, HoaDon

## UserControl Chi ti?t

### UC_BanManager
**Ch?c n?ng**: Qu?n lý bàn (Bàn)
- **Thêm bàn m?i**: Click "Thêm Bàn"
- **S?a bàn**: Ch?n bàn ? Click "S?a"
- **Xóa bàn**: Ch?n bàn ? Click "Xóa"
- **Làm m?i d? li?u**: Click "Làm m?i"

**D? li?u hi?n th?**:
- Mã Bàn
- Tên Bàn
- Tr?ng thái (Tr?ng/Có khách)

### UC_DanhMucManager
**Ch?c n?ng**: Qu?n lý danh m?c ?? u?ng
- **Thêm danh m?c m?i**: Click "Thêm Danh m?c"
- **S?a danh m?c**: Ch?n danh m?c ? Click "S?a"
- **Xóa danh m?c**: Ch?n danh m?c ? Click "Xóa"
- **Làm m?i d? li?u**: Click "Làm m?i"

**D? li?u hi?n th?**:
- Mã Danh m?c
- Tên Danh m?c

### UC_DoUongManager
**Ch?c n?ng**: Qu?n lý ?? u?ng
- **L?c theo danh m?c**: Ch?n danh m?c t? dropdown
- **Thêm ?? u?ng m?i**: Click "Thêm"
- **S?a ?? u?ng**: Ch?n ?? u?ng ? Click "S?a"
- **Xóa ?? u?ng**: Ch?n ?? u?ng ? Click "Xóa"
- **Làm m?i d? li?u**: Click "Làm m?i"

**D? li?u hi?n th?**:
- Mã ?? u?ng
- Tên ?? u?ng
- ??n giá
- Danh m?c

### UC_HoaDonManager
**Ch?c n?ng**: Qu?n lý hóa ??n (Admin)
- **Xem chi ti?t**: Ch?n hóa ??n ? Click "Chi ti?t"
- **Thanh toán**: Ch?n hóa ??n ? Click "Thanh toán"
- **Xóa hóa ??n**: Ch?n hóa ??n ? Click "Xóa"
- **Làm m?i d? li?u**: Click "Làm m?i"

**D? li?u hi?n th?**:
- Mã Hóa ??n
- Mã Bàn
- Ngày l?p
- Tr?ng thái thanh toán

## Form Dialog (Thêm/S?a)

### BanDialog
- **Tên bàn**: TextBox
- **Tr?ng thái**: ComboBox (Tr?ng/Có khách)
- **Nút**: L?u, H?y

### DanhMucDialog
- **Tên danh m?c**: TextBox
- **Nút**: L?u, H?y

### DoUongDialog
- **Tên ?? u?ng**: TextBox
- **??n giá**: TextBox (s? th?p phân)
- **Danh m?c**: ComboBox
- **Nút**: L?u, H?y

### HoaDonDetailsForm
- **DataGridView**: Hi?n th? chi ti?t hóa ??n
- **T?ng ti?n**: Label hi?n th? t?ng c?ng
- **Nút**: In, ?óng

## SalesForm (Bán hàng - Nhân viên)

**M?c ?ích**: Form cho nhân viên t?o order và thanh toán

**C?u trúc**:

**Trái - Danh sách Bàn**:
- ListBox hi?n th? t?t c? bàn
- Nhân viên ch?n bàn ?? t?o order

**Gi?a trên - Ch?n ?? u?ng**:
- DataGridView hi?n th? danh sách ?? u?ng
- S? l??ng: NumericUpDown
- Nút "Thêm vào Order"

**Gi?a d??i - Order hi?n t?i**:
- DataGridView hi?n th? chi ti?t order
  - Mã ?? u?ng
  - Tên ?? u?ng
  - S? l??ng
  - Thành ti?n
  
**Nút thao tác**:
- **Xóa m?c**: Xóa item kh?i order
- **H?y Order**: H?y order hi?n t?i
- **Thanh toán**: Hoàn t?t order
- **T?ng ti?n**: Hi?n th? t?ng ti?n c?ng l?i

**Quy trình s? d?ng**:
1. Ch?n bàn t? danh sách
2. Ch?n ?? u?ng t? b?ng
3. Nh?p s? l??ng
4. Click "Thêm vào Order"
5. L?p l?i 2-4 cho t?t c? ?? u?ng
6. Click "Thanh toán" ?? hoàn t?t

## Lu?ng D? li?u

```
Presentation Layer (Form/UserControl)
         ?
Business Logic Layer (BLL)
         ?
Data Access Layer (DAO)
         ?
Database
```

**Ví d?**: Khi nhân viên thêm ?? u?ng vào order:
1. **SalesForm** (Presentation) nh?n s? ki?n click
2. G?i **HoaDonBLL.AddOrderItem()** (Business Logic)
3. **HoaDonBLL** g?i **ChiTietHoaDonDAO.AddChiTietHoaDon()** (Data Access)
4. **DAO** th?c hi?n INSERT vào database
5. K?t qu? ???c tr? v? và hi?n th? trên UI

## Tính n?ng chính

### Admin
? Qu?n lý bàn (CRUD)
? Qu?n lý danh m?c (CRUD)
? Qu?n lý ?? u?ng (CRUD)
? Xem hóa ??n
? Thanh toán hóa ??n
? Xóa hóa ??n

### Nhân viên (User)
? T?o order m?i
? Ch?n bàn
? Thêm ?? u?ng vào order
? Xóa ?? u?ng kh?i order
? Xem t?ng ti?n
? Thanh toán order

## M? r?ng trong t??ng lai

- [ ] Thêm ch?c n?ng in hóa ??n
- [ ] Thêm báo cáo doanh thu
- [ ] Thêm tính n?ng ghi chú cho bàn
- [ ] Thêm hình ?nh cho ?? u?ng
- [ ] Thêm nhân viên, qu?n lý nhân viên
- [ ] Thêm validation d? li?u nâng cao
- [ ] Thêm xác th?c ng??i dùng

## H? tr?

N?u b?n g?p v?n ??, vui lòng:
1. Ki?m tra k?t n?i c? s? d? li?u
2. Ch?y script SQL ?? t?o b?ng
3. Ki?m tra connection string trong DataProvider
