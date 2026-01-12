namespace QuanLyQuanCafe.Models
{
    /// <summary>
    /// HoaDon (Invoice) - Represents a bill/invoice
    /// Properties: MaHD, MaBan, NgayLap, TrangThaiThanhToan
    /// </summary>
    public class HoaDon
    {
        public int MaHD { get; set; }
        public int MaBan { get; set; }
        public System.DateTime NgayLap { get; set; }
        public string TrangThaiThanhToan { get; set; } // "Ch?a thanh toán" or "?ã thanh toán"

        public HoaDon()
        {
        }

        public HoaDon(int maHD, int maBan, System.DateTime ngayLap, string trangThaiThanhToan)
        {
            MaHD = maHD;
            MaBan = maBan;
            NgayLap = ngayLap;
            TrangThaiThanhToan = trangThaiThanhToan;
        }
    }
}
