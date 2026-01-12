namespace QuanLyQuanCafe.Models
{
    /// <summary>
    /// DoUong (Drink) - Represents a drink item
    /// Properties: MaDoUong, TenDoUong, DonGia, MaDM
    /// </summary>
    public class DoUong
    {
        public int MaDoUong { get; set; }
        public string TenDoUong { get; set; }
        public decimal DonGia { get; set; }
        public int MaDM { get; set; }

        public DoUong()
        {
        }

        public DoUong(int maDoUong, string tenDoUong, decimal donGia, int maDM)
        {
            MaDoUong = maDoUong;
            TenDoUong = tenDoUong;
            DonGia = donGia;
            MaDM = maDM;
        }
    }
}
