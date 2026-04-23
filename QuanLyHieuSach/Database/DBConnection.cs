using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyHieuSach.Database
{
    public class DBConnection
    {
        private static readonly string strcon = @"Data Source=DESKTOP-MJOMII9\SQLEXPRESS;Initial Catalog=QuanLyHieuSach;Integrated Security=True";

        public static SqlConnection GetDBConnection()
        {
            return new SqlConnection(strcon);
        }
        public static int ExecuteNonQuery(string sql, SqlParameter[] pa = null)
        {
            using (SqlConnection conn = GetDBConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                if (pa != null) cmd.Parameters.AddRange(pa);
                
                return cmd.ExecuteNonQuery();
            }
        }
        public static DataTable GetDataTable(string sql, SqlParameter[] pa = null)
        {
            using (SqlConnection conn = GetDBConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                if (pa != null) cmd.Parameters.AddRange(pa);
                conn.Open();
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
