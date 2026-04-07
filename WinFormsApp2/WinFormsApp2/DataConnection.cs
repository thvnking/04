using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace WinFormsApp2
{
    class DataConnection
    {
        private string connectionString = @"Server=localhost;Database=QLLS;Trusted_Connection=True;TrustServerCertificate=True";
        public DataTable GetDataTable(string sql, Dictionary<string, object> parameters = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    AddParameters(cmd, parameters);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    try
                    {
                        da.Fill(dt);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi lấy dữ liệu:\n" + ex.Message);
                    }
                }
            }
            return dt;
        }
        public bool ExecuteNonQuery(string sql, Dictionary<string, object> parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        AddParameters(cmd, parameters);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi cập nhật dữ liệu:\n" + ex.Message);
                    return false;
                }
            }
        }
        public object ExecuteScalar(string sql, Dictionary<string, object> parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        AddParameters(cmd, parameters);
                        return cmd.ExecuteScalar();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi truy vấn giá trị đơn:\n" + ex.Message);
                    return null;
                }
            }
        }
        private void AddParameters(SqlCommand cmd, Dictionary<string, object> parameters)
        {
            if (parameters != null)
            {
                foreach (var item in parameters)
                {
                    cmd.Parameters.AddWithValue(item.Key, item.Value ?? DBNull.Value);
                }
            }
        }
        // 4. Kiểm tra kết nối
        public bool TestConnection()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try { conn.Open(); return true; }
                catch { return false; }
            }
        }
    }
}