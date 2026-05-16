using BelajarWinform.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BelajarWinform.Controllers
{
    class c_user
    {
        UserContext context = new UserContext(); //objek buat nerusin ke UserContext.cs
        public string Validation(User user) //methode buat validasi
        {
            if (string.IsNullOrWhiteSpace(user.nama) || string.IsNullOrWhiteSpace(user.asal))
            {
                return "Semua data harus diisi!";
            }

            if (user.umur <= 0)
            {
                return "Umur tidak boleh 0 atau dibawah 0";
            }

            return null;
        }

        public List<User> Read() //method ngebaca data
        {
            return context.Read();
        }

        public string Create(User user) //method nambah data
        {
            string validation = Validation(user);

            if (validation != null)
            {
                return validation;
            }

            context.Create(user);

            return "Data Berhasil ditambahkan";
        }
        
        public string Update(User user) //methode untuk update
        {
            string validation = Validation(user);

            if (validation != null)
            {
                return validation;
            }

            context.Create(user);

            return "Data Berhasil diupdate";

        }

        public string Delete(int id) //method delete
        {
            context.Delete(id);

            return "Data berhasil dihapus";
        }
    }
}