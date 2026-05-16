using BelajarWinform.Controllers;
using BelajarWinform.Controllers;
using BelajarWinform.Helpers;
using BelajarWinform.Models;
using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BelajarWinform
{
    public partial class Dashboard : Form
    {
        private string username;

        c_user controller = new c_user(); //membuat object controller untuk mengakses fungsi CRUD pada controller c_user
        public Dashboard(string username)
        {
            InitializeComponent();
            this.username = username;
            LabelDashboard.Text += $" {this.username}";
            this.StartPosition = FormStartPosition.CenterScreen;
            DgUser.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            LoadData(); //encapsulasi
            DgUser.ReadOnly = true;
        }

        public void LoadData() //READ
        {
            List<User> listUser = controller.Read(); //mengambil data user dari controller

            DgUser.DataSource = null;
            DgUser.DataSource = listUser;
        }

        private void btnTambah_Click(object sender, EventArgs e) //CREATE
        {
            FormInputUser form = new FormInputUser();
            if (form.ShowDialog() == DialogResult.OK)
            {
                string result = controller.Create(form.UserData);

                MessageBox.Show(
                    result,
                    "Informasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadData();
            }

        }

        private void btnEdit_Click(object sender, EventArgs e) //UPDATE
        {
            if (DgUser.CurrentRow != null)
            {
                User selectedUser = (User)DgUser.CurrentRow.DataBoundItem;
                FormInputUser form = new FormInputUser(selectedUser);

                if (form.ShowDialog() == DialogResult.OK)
                {
                    string result = controller.Update(form.UserData);

                    MessageBox.Show(
                        result,
                        "Informasi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                LoadData();
            }
            else
            {
                MessageBox.Show( //Menampilkan pesan jika tidak ada data yang dipilih untuk diedit
                    "Pilih data yang ingin diedit",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnHapus_Click(object sender, EventArgs e) //DELETE
        {
            if (DgUser.CurrentRow != null)
            {
                User selectedUser = (User)DgUser.CurrentRow.DataBoundItem;
                DialogResult dr = MessageBox.Show( //Menampilkan konfirmasi sebelum menghapus data
                    "Apakah Anda yakin ingin menghapus user?",
                    "Konfirmasi Hapus",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {

                    string result = controller.Delete(selectedUser.id); //Mengirim id user ke controller untuk dihapus dari database

                    MessageBox.Show(
                        result,
                        "Informasi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    LoadData();
                }

            }
            else
            {
                MessageBox.Show( //Menampilkan pesan jika tidak ada data yang dipilih untuk dihapus
                    "Pilih data yang ingin dihapus",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }
}