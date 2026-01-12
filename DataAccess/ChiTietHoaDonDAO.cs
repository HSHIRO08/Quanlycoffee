using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using QuanLyQuanCafe.Models;

namespace QuanLyQuanCafe.DataAccess
{
    /// <summary>
    /// ChiTietHoaDonDAO - Data Access Object for ChiTietHoaDon (Invoice Detail) entity
    /// </summary>
    public class ChiTietHoaDonDAO
    {
        private DataProvider _dataProvider;

        public ChiTietHoaDonDAO()
        {
            _dataProvider = new DataProvider();
        }

        public List<ChiTietHoaDon> GetChiTietByHoaDon(int maHD)
        {
            List<ChiTietHoaDon> list = new List<ChiTietHoaDon>();
            string query = "SELECT * FROM ChiTietHoaDon WHERE MaHD = @MaHD";
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@MaHD", maHD)
            };
            DataTable data = _dataProvider.ExecuteQuery(query, parameters);

            foreach (DataRow row in data.Rows)
            {
                ChiTietHoaDon ct = new ChiTietHoaDon(
                    Convert.ToInt32(row["MaHD"]),
                    Convert.ToInt32(row["MaDoUong"]),
                    Convert.ToInt32(row["SoLuong"]),
                    Convert.ToDecimal(row["ThanhTien"])
                );
                list.Add(ct);
            }
            return list;
        }

        public bool AddChiTietHoaDon(ChiTietHoaDon chiTiet)
        {
            string query = "INSERT INTO ChiTietHoaDon (MaHD, MaDoUong, SoLuong, ThanhTien) VALUES (@MaHD, @MaDoUong, @SoLuong, @ThanhTien)";
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@MaHD", chiTiet.MaHD),
                new SqlParameter("@MaDoUong", chiTiet.MaDoUong),
                new SqlParameter("@SoLuong", chiTiet.SoLuong),
                new SqlParameter("@ThanhTien", chiTiet.ThanhTien)
            };
            return _dataProvider.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool UpdateChiTietHoaDon(ChiTietHoaDon chiTiet)
        {
            string query = "UPDATE ChiTietHoaDon SET SoLuong = @SoLuong, ThanhTien = @ThanhTien WHERE MaHD = @MaHD AND MaDoUong = @MaDoUong";
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@MaHD", chiTiet.MaHD),
                new SqlParameter("@MaDoUong", chiTiet.MaDoUong),
                new SqlParameter("@SoLuong", chiTiet.SoLuong),
                new SqlParameter("@ThanhTien", chiTiet.ThanhTien)
            };
            return _dataProvider.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool DeleteChiTietHoaDon(int maHD, int maDoUong)
        {
            string query = "DELETE FROM ChiTietHoaDon WHERE MaHD = @MaHD AND MaDoUong = @MaDoUong";
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@MaHD", maHD),
                new SqlParameter("@MaDoUong", maDoUong)
            };
            return _dataProvider.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool DeleteChiTietByHoaDon(int maHD)
        {
            string query = "DELETE FROM ChiTietHoaDon WHERE MaHD = @MaHD";
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@MaHD", maHD)
            };
            return _dataProvider.ExecuteNonQuery(query, parameters) > 0;
        }
    }
}
