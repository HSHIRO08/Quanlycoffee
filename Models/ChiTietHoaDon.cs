namespace QuanLyQuanCafe.Models
{
    /// <summary>
    /// ChiTietHoaDon (Invoice Detail) - Represents line items in a bill
    /// Properties: MaHD, MaDoUong, SoLuong, ThanhTien
    /// </summary>
    public class ChiTietHoaDon
    {
        public int MaHD { get; set; }
        public int MaDoUong { get; set; }
        public int SoLuong { get; set; }
        public decimal ThanhTien { get; set; }

        public ChiTietHoaDon()
        {
        }

        public ChiTietHoaDon(int maHD, int maDoUong, int soLuong, decimal thanhTien)
        {
            MaHD = maHD;
            MaDoUong = maDoUong;
            SoLuong = soLuong;
            ThanhTien = thanhTien;
        }
    }
}
