namespace BelajarWinform
{
    partial class Dashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            LabelDashboard = new Label();
            DgUser = new DataGridView();
            btnTambah = new Button();
            btnEdit = new Button();
            btnHapus = new Button();
            ((System.ComponentModel.ISupportInitialize)DgUser).BeginInit();
            SuspendLayout();
            // 
            // LabelDashboard
            // 
            LabelDashboard.AutoSize = true;
            LabelDashboard.BackColor = Color.Transparent;
            LabelDashboard.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            LabelDashboard.ForeColor = Color.White;
            LabelDashboard.Location = new Point(51, 62);
            LabelDashboard.Name = "LabelDashboard";
            LabelDashboard.Size = new Size(287, 48);
            LabelDashboard.TabIndex = 0;
            LabelDashboard.Text = "Selamat Datang";
            // 
            // DgUser
            // 
            DgUser.BackgroundColor = Color.White;
            DgUser.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgUser.Location = new Point(68, 129);
            DgUser.Name = "DgUser";
            DgUser.RowHeadersWidth = 62;
            DgUser.Size = new Size(929, 403);
            DgUser.TabIndex = 1;
            // 
            // btnTambah
            // 
            btnTambah.BackColor = Color.DarkOrange;
            btnTambah.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTambah.ForeColor = Color.White;
            btnTambah.Location = new Point(634, 62);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(156, 48);
            btnTambah.TabIndex = 2;
            btnTambah.Text = "Tambah";
            btnTambah.UseVisualStyleBackColor = false;
            btnTambah.Click += btnTambah_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.LimeGreen;
            btnEdit.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(821, 62);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(156, 48);
            btnEdit.TabIndex = 3;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnHapus
            // 
            btnHapus.BackColor = Color.Red;
            btnHapus.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHapus.ForeColor = Color.White;
            btnHapus.Location = new Point(825, 542);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(156, 48);
            btnHapus.TabIndex = 4;
            btnHapus.Text = "Hapus";
            btnHapus.UseVisualStyleBackColor = false;
            btnHapus.Click += btnHapus_Click;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.bg;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1054, 616);
            Controls.Add(btnHapus);
            Controls.Add(btnEdit);
            Controls.Add(btnTambah);
            Controls.Add(DgUser);
            Controls.Add(LabelDashboard);
            Name = "Dashboard";
            Text = "Dashboard";
            ((System.ComponentModel.ISupportInitialize)DgUser).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LabelDashboard;
        private DataGridView DgUser;
        private Button btnTambah;
        private Button btnEdit;
        private Button btnHapus;
    }
}