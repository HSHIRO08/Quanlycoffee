using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using QuanLyQuanCafe.Models;

namespace QuanLyQuanCafe.DataAccess
{
    /// <summary>
    /// DanhMucDAO - Data Access Object for DanhMuc (Category) entity
    /// </summary>
    public class DanhMucDAO
    {
        private DataProvider _dataProvider;

        public DanhMucDAO()
        {
            _dataProvider = new DataProvider();
        }

        public List<DanhMuc> GetAllDanhMuc()
        {
            List<DanhMuc> list = new List<DanhMuc>();
            string query = "SELECT * FROM DanhMuc";
            DataTable data = _dataProvider.ExecuteQuery(query);

            foreach (DataRow row in data.Rows)
            {
                DanhMuc dm = new DanhMuc(
                    Convert.ToInt32(row["MaDM"]),
                    row["TenDM"].ToString()
                );
                list.Add(dm);
            }
            return list;
        }

        public DanhMuc GetDanhMucById(int maDM)
        {
            string query = "SELECT * FROM DanhMuc WHERE MaDM = @MaDM";
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@MaDM", maDM)
            };
            DataTable data = _dataProvider.ExecuteQuery(query, parameters);

            if (data.Rows.Count > 0)
            {
                DataRow row = data.Rows[0];
                return new DanhMuc(
                    Convert.ToInt32(row["MaDM"]),
                    row["TenDM"].ToString()
                );
            }
            return null;
        }

        public bool AddDanhMuc(DanhMuc danhMuc)
        {
            string query = "INSERT INTO DanhMuc (TenDM) VALUES (@TenDM)";
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@TenDM", danhMuc.TenDM)
            };
            return _dataProvider.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool UpdateDanhMuc(DanhMuc danhMuc)
        {
            string query = "UPDATE DanhMuc SET TenDM = @TenDM WHERE MaDM = @MaDM";
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@MaDM", danhMuc.MaDM),
                new SqlParameter("@TenDM", danhMuc.TenDM)
            };
            return _dataProvider.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool DeleteDanhMuc(int maDM)
        {
            string query = "DELETE FROM DanhMuc WHERE MaDM = @MaDM";
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@MaDM", maDM)
            };
            return _dataProvider.ExecuteNonQuery(query, parameters) > 0;
        }
    }
}
