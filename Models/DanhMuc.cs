namespace QuanLyQuanCafe.Models
{
    /// <summary>
    /// DanhMuc (Category) - Represents a drink category
    /// Properties: MaDM, TenDM
    /// </summary>
    public class DanhMuc
    {
        public int MaDM { get; set; }
        public string TenDM { get; set; }

        public DanhMuc()
        {
        }

        public DanhMuc(int maDM, string tenDM)
        {
            MaDM = maDM;
            TenDM = tenDM;
        }
    }
}
