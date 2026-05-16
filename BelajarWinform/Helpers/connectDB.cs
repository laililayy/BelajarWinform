using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;

namespace BelajarWinform.Helpers
{
    public class connectDB
    {
        //ini inisialisasi database
        private static string connString =
            "Host=localhost;" +
            "Port=5432;" +
            "Username=postgres;" +
            "Password=admin123;" + //password kalian
            "Database=winform;"; //database kalian
        public static NpgsqlConnection GetConn() //ini method manggil database
        {
            NpgsqlConnection conn = new NpgsqlConnection(connString);

            try
            {
                conn.Open();
                //MessageBox.Show("Koneksi Berhasil"); comment ini jika sudah koneksi berhasil agar tidak muncul ketika buka tab
            }
            catch (Exception ex)
            {
                MessageBox.Show("Koneksi gagal di : " + ex.Message);
            }

            return conn;
        }

    }
}
