using System;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyQuanCafe.DataAccess
{
    /// <summary>
    /// DataProvider - Provides database connection and basic data operations
    /// This class handles all database connections and SQL command execution
    /// </summary>
    public class DataProvider
    {
        private string _connectionString;

        public DataProvider()
        {
            // Windows Authentication (Integrated Security)
            _connectionString = "Server=.;Database=QuanLyQuanCafe;Integrated Security=true;";
        }

        /// <summary>
        /// Gets a new database connection
        /// </summary>
        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        /// <summary>
        /// Executes a non-query command (INSERT, UPDATE, DELETE)
        /// </summary>
        public int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    try
                    {
                        conn.Open();
                        return cmd.ExecuteNonQuery();
                    }
                    catch (SqlException ex)
                    {
                        throw new Exception("Database error: " + ex.Message);
                    }
                }
            }
        }

        /// <summary>
        /// Executes a query that returns a scalar value
        /// </summary>
        public object ExecuteScalar(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    try
                    {
                        conn.Open();
                        return cmd.ExecuteScalar();
                    }
                    catch (SqlException ex)
                    {
                        throw new Exception("Database error: " + ex.Message);
                    }
                }
            }
        }

        /// <summary>
        /// Executes a query that returns a DataTable
        /// </summary>
        public DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            DataTable data = new DataTable();
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    try
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        adapter.Fill(data);
                    }
                    catch (SqlException ex)
                    {
                        throw new Exception("Database error: " + ex.Message);
                    }
                }
            }
            return data;
        }
    }
}
