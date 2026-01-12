using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using QuanLyQuanCafe.Models;

namespace QuanLyQuanCafe.DataAccess
{
    /// <summary>
    /// HoaDonDAO - Data Access Object for HoaDon (Invoice) entity
    /// </summary>
    public class HoaDonDAO
    {
        private DataProvider _dataProvider;

        public HoaDonDAO()
        {
            _dataProvider = new DataProvider();
        }

        public List<HoaDon> GetAllHoaDon()
        {
            List<HoaDon> list = new List<HoaDon>();
            string query = "SELECT * FROM HoaDon";
            DataTable data = _dataProvider.ExecuteQuery(query);

            foreach (DataRow row in data.Rows)
            {
                HoaDon hd = new HoaDon(
                    Convert.ToInt32(row["MaHD"]),
                    Convert.ToInt32(row["MaBan"]),
                    Convert.ToDateTime(row["NgayLap"]),
                    row["TrangThaiThanhToan"].ToString()
                );
                list.Add(hd);
            }
            return list;
        }

        public HoaDon GetHoaDonById(int maHD)
        {
            string query = "SELECT * FROM HoaDon WHERE MaHD = @MaHD";
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@MaHD", maHD)
            };
            DataTable data = _dataProvider.ExecuteQuery(query, parameters);

            if (data.Rows.Count > 0)
            {
                DataRow row = data.Rows[0];
                return new HoaDon(
                    Convert.ToInt32(row["MaHD"]),
                    Convert.ToInt32(row["MaBan"]),
                    Convert.ToDateTime(row["NgayLap"]),
                    row["TrangThaiThanhToan"].ToString()
                );
            }
            return null;
        }

        public int AddHoaDon(HoaDon hoaDon)
        {
            string query = "INSERT INTO HoaDon (MaBan, NgayLap, TrangThaiThanhToan) VALUES (@MaBan, @NgayLap, @TrangThaiThanhToan); SELECT SCOPE_IDENTITY()";
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@MaBan", hoaDon.MaBan),
                new SqlParameter("@NgayLap", hoaDon.NgayLap),
                new SqlParameter("@TrangThaiThanhToan", hoaDon.TrangThaiThanhToan)
            };
            object result = _dataProvider.ExecuteScalar(query, parameters);
            return result != null ? Convert.ToInt32(result) : -1;
        }

        public bool UpdateHoaDon(HoaDon hoaDon)
        {
            string query = "UPDATE HoaDon SET MaBan = @MaBan, NgayLap = @NgayLap, TrangThaiThanhToan = @TrangThaiThanhToan WHERE MaHD = @MaHD";
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@MaHD", hoaDon.MaHD),
                new SqlParameter("@MaBan", hoaDon.MaBan),
                new SqlParameter("@NgayLap", hoaDon.NgayLap),
                new SqlParameter("@TrangThaiThanhToan", hoaDon.TrangThaiThanhToan)
            };
            return _dataProvider.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool DeleteHoaDon(int maHD)
        {
            string query = "DELETE FROM HoaDon WHERE MaHD = @MaHD";
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@MaHD", maHD)
            };
            return _dataProvider.ExecuteNonQuery(query, parameters) > 0;
        }
    }
}
