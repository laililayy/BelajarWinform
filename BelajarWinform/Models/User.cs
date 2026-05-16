using System;
using System.Collections.Generic;
using System.Text;

namespace BelajarWinform
{
    public class User
    {
        public int id { get; set; } //tambahan id
        public string nama { get; set; }
        public int umur { get; set; }
        public string asal { get; set; }

        public User(int id, string nama, int umur, string asal) //construktor
        {
            this.id = id;
            this.nama = nama;
            this.umur = umur;
            this.asal = asal;
        }
    }
}
