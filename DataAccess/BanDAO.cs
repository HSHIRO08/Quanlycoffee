using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using QuanLyQuanCafe.Models;

namespace QuanLyQuanCafe.DataAccess
{
    /// <summary>
    /// BanDAO - Data Access Object for Ban (Table) entity
    /// Handles all database operations for tables
    /// </summary>
    public class BanDAO
    {
        private DataProvider _dataProvider;

        public BanDAO()
        {
            _dataProvider = new DataProvider();
        }

        /// <summary>
        /// Get all tables
        /// </summary>
        public List<Ban> GetAllBan()
        {
            List<Ban> list = new List<Ban>();
            string query = "SELECT * FROM Ban";
            DataTable data = _dataProvider.ExecuteQuery(query);

            foreach (DataRow row in data.Rows)
            {
                Ban ban = new Ban(
                    Convert.ToInt32(row["MaBan"]),
                    row["TenBan"].ToString(),
                    row["TrangThai"].ToString()
                );
                list.Add(ban);
            }
            return list;
        }

        /// <summary>
        /// Get table by ID
        /// </summary>
        public Ban GetBanById(int maBan)
        {
            string query = "SELECT * FROM Ban WHERE MaBan = @MaBan";
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@MaBan", maBan)
            };
            DataTable data = _dataProvider.ExecuteQuery(query, parameters);

            if (data.Rows.Count > 0)
            {
                DataRow row = data.Rows[0];
                return new Ban(
                    Convert.ToInt32(row["MaBan"]),
                    row["TenBan"].ToString(),
                    row["TrangThai"].ToString()
                );
            }
            return null;
        }

        /// <summary>
        /// Add new table
        /// </summary>
        public bool AddBan(Ban ban)
        {
            string query = "INSERT INTO Ban (TenBan, TrangThai) VALUES (@TenBan, @TrangThai)";
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@TenBan", ban.TenBan),
                new SqlParameter("@TrangThai", ban.TrangThai)
            };
            return _dataProvider.ExecuteNonQuery(query, parameters) > 0;
        }

        /// <summary>
        /// Update table
        /// </summary>
        public bool UpdateBan(Ban ban)
        {
            string query = "UPDATE Ban SET TenBan = @TenBan, TrangThai = @TrangThai WHERE MaBan = @MaBan";
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@MaBan", ban.MaBan),
                new SqlParameter("@TenBan", ban.TenBan),
                new SqlParameter("@TrangThai", ban.TrangThai)
            };
            return _dataProvider.ExecuteNonQuery(query, parameters) > 0;
        }

        /// <summary>
        /// Delete table
        /// </summary>
        public bool DeleteBan(int maBan)
        {
            string query = "DELETE FROM Ban WHERE MaBan = @MaBan";
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@MaBan", maBan)
            };
            return _dataProvider.ExecuteNonQuery(query, parameters) > 0;
        }
    }
}
