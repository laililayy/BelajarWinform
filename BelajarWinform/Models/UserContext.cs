using Microsoft.VisualBasic.ApplicationServices;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography;
using System.Text;
using BelajarWinform.Helpers;

namespace BelajarWinform.Models
{
    class UserContext
    {
        public List<User> Read()
        {
            List<User> listuser = new List<User>();
            
            using (NpgsqlConnection conn = connectDB.GetConn())
            {
                string sql = "SELECT id, nama, umur, asal FROM users ORDER BY id ASC";
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    using (NpgsqlDataReader dr = cmd.ExecuteReader())
                    {
                        while(dr.Read())
                        {
                            listuser.Add(new User(
                                Convert.ToInt32(dr["id"]),
                                dr["nama"].ToString(),
                                Convert.ToInt32(dr["umur"]),
                                dr["asal"].ToString()
                                ));
                        }
                    }
                }
            }
            return listuser;
        }
        public void Create(User user)
        {
            using NpgsqlConnection conn = connectDB.GetConn();
                {
                string sql = "INSERT INTO users (nama, umur, asal) values (@nama, @umur, @asal)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("nama", user.nama);
                    cmd.Parameters.AddWithValue("umur", user.umur);
                    cmd.Parameters.AddWithValue("asal", user.asal);

                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void Update (User user)
        {
            using (NpgsqlConnection conn = connectDB.GetConn())
            {
                string sql = "UPDATE users SET nama= @nama, umur=@umur, asal=@asal WHERE id=@id";
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("nama", user.nama);
                    cmd.Parameters.AddWithValue("umur", user.umur);
                    cmd.Parameters.AddWithValue("asal", user.asal);
                    cmd.Parameters.AddWithValue("id", user.id);

                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void Delete(int id)
        {
            using (NpgsqlConnection conn = connectDB.GetConn())
            {
                string sql = "DELETE FROM users SET WHERE id=@id";
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("id", id);

                    cmd.ExecuteNonQuery();
                }

                }
            }
    }

}
