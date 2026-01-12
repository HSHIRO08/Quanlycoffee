namespace QuanLyQuanCafe.Models
{
    /// <summary>
    /// Ban (Table) - Represents a table in the cafe
    /// Properties: MaBan, TenBan, TrangThai (Available/Occupied)
    /// </summary>
    public class Ban
    {
        public int MaBan { get; set; }
        public string TenBan { get; set; }
        public string TrangThai { get; set; } // "Tr?ng" or "Có khách"

        public Ban()
        {
        }

        public Ban(int maBan, string tenBan, string trangThai)
        {
            MaBan = maBan;
            TenBan = tenBan;
            TrangThai = trangThai;
        }
    }
}
