using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using QuanLyQuanCafe.Models;

namespace QuanLyQuanCafe.DataAccess
{
    /// <summary>
    /// DoUongDAO - Data Access Object for DoUong (Drink) entity
    /// </summary>
    public class DoUongDAO
    {
        private DataProvider _dataProvider;

        public DoUongDAO()
        {
            _dataProvider = new DataProvider();
        }

        public List<DoUong> GetAllDoUong()
        {
            List<DoUong> list = new List<DoUong>();
            string query = "SELECT * FROM DoUong";
            DataTable data = _dataProvider.ExecuteQuery(query);

            foreach (DataRow row in data.Rows)
            {
                DoUong du = new DoUong(
                    Convert.ToInt32(row["MaDoUong"]),
                    row["TenDoUong"].ToString(),
                    Convert.ToDecimal(row["DonGia"]),
                    Convert.ToInt32(row["MaDM"])
                );
                list.Add(du);
            }
            return list;
        }

        public List<DoUong> GetDoUongByCategory(int maDM)
        {
            List<DoUong> list = new List<DoUong>();
            string query = "SELECT * FROM DoUong WHERE MaDM = @MaDM";
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@MaDM", maDM)
            };
            DataTable data = _dataProvider.ExecuteQuery(query, parameters);

            foreach (DataRow row in data.Rows)
            {
                DoUong du = new DoUong(
                    Convert.ToInt32(row["MaDoUong"]),
                    row["TenDoUong"].ToString(),
                    Convert.ToDecimal(row["DonGia"]),
                    Convert.ToInt32(row["MaDM"])
                );
                list.Add(du);
            }
            return list;
        }

        public DoUong GetDoUongById(int maDoUong)
        {
            string query = "SELECT * FROM DoUong WHERE MaDoUong = @MaDoUong";
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@MaDoUong", maDoUong)
            };
            DataTable data = _dataProvider.ExecuteQuery(query, parameters);

            if (data.Rows.Count > 0)
            {
                DataRow row = data.Rows[0];
                return new DoUong(
                    Convert.ToInt32(row["MaDoUong"]),
                    row["TenDoUong"].ToString(),
                    Convert.ToDecimal(row["DonGia"]),
                    Convert.ToInt32(row["MaDM"])
                );
            }
            return null;
        }

        public bool AddDoUong(DoUong doUong)
        {
            string query = "INSERT INTO DoUong (TenDoUong, DonGia, MaDM) VALUES (@TenDoUong, @DonGia, @MaDM)";
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@TenDoUong", doUong.TenDoUong),
                new SqlParameter("@DonGia", doUong.DonGia),
                new SqlParameter("@MaDM", doUong.MaDM)
            };
            return _dataProvider.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool UpdateDoUong(DoUong doUong)
        {
            string query = "UPDATE DoUong SET TenDoUong = @TenDoUong, DonGia = @DonGia, MaDM = @MaDM WHERE MaDoUong = @MaDoUong";
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@MaDoUong", doUong.MaDoUong),
                new SqlParameter("@TenDoUong", doUong.TenDoUong),
                new SqlParameter("@DonGia", doUong.DonGia),
                new SqlParameter("@MaDM", doUong.MaDM)
            };
            return _dataProvider.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool DeleteDoUong(int maDoUong)
        {
            string query = "DELETE FROM DoUong WHERE MaDoUong = @MaDoUong";
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@MaDoUong", maDoUong)
            };
            return _dataProvider.ExecuteNonQuery(query, parameters) > 0;
        }
    }
}
