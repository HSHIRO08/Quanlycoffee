# C?u trúc D? án - Qu?n lý Quán Cafe

## S? ?? Th? m?c

```
QuanLyQuanCafe/
??? Models/                          (Entities)
?   ??? Ban.cs                      (Bàn - Table)
?   ??? DanhMuc.cs                  (Danh m?c)
?   ??? DoUong.cs                   (?? u?ng - Drink)
?   ??? HoaDon.cs                   (Hóa ??n - Invoice)
?   ??? ChiTietHoaDon.cs            (Chi ti?t Hóa ??n)
?
??? DataAccess/                      (DAL - Data Access Layer)
?   ??? DataProvider.cs             (K?t n?i c? s? d? li?u)
?   ??? BanDAO.cs                   (CRUD Ban)
?   ??? DanhMucDAO.cs               (CRUD DanhMuc)
?   ??? DoUongDAO.cs                (CRUD DoUong)
?   ??? HoaDonDAO.cs                (CRUD HoaDon)
?   ??? ChiTietHoaDonDAO.cs         (CRUD ChiTietHoaDon)
?
??? BusinessLogic/                   (BLL - Business Logic Layer)
?   ??? BanBLL.cs                   (Logic Ban)
?   ??? DanhMucBLL.cs               (Logic DanhMuc)
?   ??? DoUongBLL.cs                (Logic DoUong)
?   ??? HoaDonBLL.cs                (Logic HoaDon)
?   ??? ChiTietHoaDonBLL.cs         (Logic ChiTietHoaDon)
?
??? Forms/                           (WinForm)
?   ??? MainForm.cs                 (Form chính)
?   ??? LoginForm.cs                (Form ??ng nh?p)
?   ??? AdminForm.cs                (Form qu?n lý)
?   ??? SalesForm.cs                (Form bán hàng)
?   ??? HoaDonDetailsForm.cs        (Form chi ti?t hóa ??n)
?
??? UserControls/                    (User Control)
?   ??? UC_BanManager.cs            (Qu?n lý Bàn)
?   ??? UC_DanhMucManager.cs        (Qu?n lý Danh m?c)
?   ??? UC_DoUongManager.cs         (Qu?n lý ?? u?ng)
?   ??? UC_HoaDonManager.cs         (Qu?n lý Hóa ??n)
?
??? Dialogs/                         (Dialog Forms)
?   ??? BanDialog.cs                (Thêm/S?a Bàn)
?   ??? DanhMucDialog.cs            (Thêm/S?a Danh m?c)
?   ??? DoUongDialog.cs             (Thêm/S?a ?? u?ng)
?
??? Database/
?   ??? QuanLyQuanCafe.sql          (Script t?o CSDL)
?
??? Program.cs                       (Entry Point)
??? ARCHITECTURE.md                  (Tài li?u ki?n trúc)
??? WINFORM_GUIDE.md                 (H??ng d?n WinForm)
??? QuanLyQuanCafe.csproj           (Project file)
```

## Tóm t?t Các L?p

### Layer 1: Models (Entities)
| L?p | Thu?c tính | M?c ?ích |
|-----|----------|---------|
| Ban | MaBan, TenBan, TrangThai | ??i di?n cho bàn trong quán |
| DanhMuc | MaDM, TenDM | Danh m?c ?? u?ng |
| DoUong | MaDoUong, TenDoUong, DonGia, MaDM | ?? u?ng |
| HoaDon | MaHD, MaBan, NgayLap, TrangThaiThanhToan | Hóa ??n |
| ChiTietHoaDon | MaHD, MaDoUong, SoLuong, ThanhTien | Chi ti?t hóa ??n |

### Layer 2: Data Access (DAO)
| DAO | Ch?c n?ng |
|-----|----------|
| DataProvider | Cung c?p k?t n?i và th?c thi SQL |
| BanDAO | GetAllBan, GetBanById, AddBan, UpdateBan, DeleteBan |
| DanhMucDAO | GetAllDanhMuc, GetDanhMucById, AddDanhMuc, UpdateDanhMuc, DeleteDanhMuc |
| DoUongDAO | GetAllDoUong, GetDoUongByCategory, GetDoUongById, AddDoUong, UpdateDoUong, DeleteDoUong |
| HoaDonDAO | GetAllHoaDon, GetHoaDonById, AddHoaDon, UpdateHoaDon, DeleteHoaDon |
| ChiTietHoaDonDAO | GetChiTietByHoaDon, AddChiTietHoaDon, UpdateChiTietHoaDon, DeleteChiTietHoaDon |

### Layer 3: Business Logic (BLL)
| BLL | Ch?c n?ng |
|-----|----------|
| BanBLL | Xác th?c, GetAllBan, AddBan, UpdateBan, DeleteBan, GetAvailableBan |
| DanhMucBLL | Xác th?c, CRUD DanhMuc |
| DoUongBLL | Xác th?c, CRUD DoUong, Filter theo danh m?c |
| HoaDonBLL | CreateHoaDon, PaymentHoaDon, AddOrderItem, GetTotalAmount |
| ChiTietHoaDonBLL | Xác th?c, CRUD ChiTietHoaDon |

### Layer 4: Presentation (Forms/UserControls)
| Form/UC | Vai trò |
|---------|--------|
| LoginForm | Xác th?c ng??i dùng |
| MainForm | ?i?u h??ng chính |
| AdminForm | Container cho UserControl |
| UC_BanManager | Qu?n lý bàn (Admin) |
| UC_DanhMucManager | Qu?n lý danh m?c (Admin) |
| UC_DoUongManager | Qu?n lý ?? u?ng (Admin) |
| UC_HoaDonManager | Qu?n lý hóa ??n (Admin) |
| SalesForm | Bán hàng (Nhân viên) |
| BanDialog, DanhMucDialog, DoUongDialog | Dialog thêm/s?a |
| HoaDonDetailsForm | Xem chi ti?t hóa ??n |

## Quy trình T?o Order (Nhân viên)

```
1. Ch?n Bàn
   ??> SalesForm.LstTables_SelectedIndexChanged()
       ??> CreateNewOrder(maBan)
           ??> HoaDonBLL.CreateHoaDon(maBan)
               ??> HoaDonDAO.AddHoaDon()
                   ??> INSERT HoaDon

2. Ch?n ?? u?ng
   ??> SalesForm.dgvDrinks (DataGridView)
       ??> DoUongBLL.GetAllDoUong()
           ??> DoUongDAO.GetAllDoUong()
               ??> SELECT DoUong

3. Thêm vào Order
   ??> SalesForm.BtnAddToOrder_Click()
       ??> HoaDonBLL.AddOrderItem(maHD, maDoUong, quantity)
           ??> ChiTietHoaDonDAO.AddChiTietHoaDon()
               ??> INSERT ChiTietHoaDon

4. Tính toán T?ng ti?n
   ??> HoaDonBLL.GetTotalAmount(maHD)
       ??> ChiTietHoaDonDAO.GetChiTietByHoaDon()
           ??> SELECT * FROM ChiTietHoaDon

5. Thanh toán
   ??> SalesForm.BtnCheckout_Click()
       ??> HoaDonBLL.PaymentHoaDon(maHD)
           ??> HoaDonDAO.UpdateHoaDon()
               ??> UPDATE HoaDon SET TrangThaiThanhToan
```

## Quy trình Qu?n lý ?? u?ng (Admin)

```
1. Xem danh sách
   ??> UC_DoUongManager.LoadData()
       ??> DoUongBLL.GetAllDoUong()
           ??> DoUongDAO.GetAllDoUong()
               ??> SELECT DoUong

2. Thêm m?i
   ??> UC_DoUongManager.BtnAdd_Click()
       ??> DoUongDialog (Form m?)
           ??> BtnSave_Click()
               ??> DoUongBLL.AddDoUong()
                   ??> DoUongDAO.AddDoUong()
                       ??> INSERT DoUong

3. S?a
   ??> UC_DoUongManager.BtnEdit_Click()
       ??> DoUongDialog (Form m? v?i d? li?u c?)
           ??> BtnSave_Click()
               ??> DoUongBLL.UpdateDoUong()
                   ??> DoUongDAO.UpdateDoUong()
                       ??> UPDATE DoUong

4. Xóa
   ??> UC_DoUongManager.BtnDelete_Click()
       ??> DoUongBLL.DeleteDoUong()
           ??> DoUongDAO.DeleteDoUong()
               ??> DELETE DoUong
```

## M?i quan h? B?ng

```
DanhMuc (1) ???????? (N) DoUong
   ?                     ?
   ?                     ?
   ?                     ?
Ban (1) ?????? (N) HoaDon
              ?
              ?
              ?
         ChiTietHoaDon ???
              ?          ?
              ?          ????? DoUong
              ?          ?
              ????????????
```

## Công ngh? s? d?ng

- **Framework**: .NET Framework 4.7.2
- **Database**: SQL Server
- **UI**: WinForms
- **Architecture**: 3-Layer (Presentation, Business Logic, Data Access)
- **Design Pattern**: DAO (Data Access Object), BLL (Business Logic Layer)

## B?o trì

### Thêm tính n?ng m?i
1. T?o Model (n?u c?n th?c th? m?i)
2. T?o DAO class v?i các ph??ng th?c CRUD
3. T?o BLL class v?i logic
4. T?o UI (Form/UserControl)
5. K?t n?i các t?ng

### S?a l?i
1. ??nh v? l?i ? t?ng nào (Presentation/BLL/DAL)
2. S?a ??i trong t?ng ?ó
3. Test l?i

### T?i ?u hóa
- Thêm indexing trong SQL Server
- Cache d? li?u th??ng xuyên s? d?ng
- T?i ?u query
