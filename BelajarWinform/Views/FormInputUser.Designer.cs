namespace BelajarWinform
{
    partial class FormInputUser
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
            panel1 = new Panel();
            panel2 = new Panel();
            btnSimpan = new Button();
            btnBatal = new Button();
            textBoxNama = new TextBox();
            label1 = new Label();
            label2 = new Label();
            textBoxUmur = new TextBox();
            label3 = new Label();
            textBoxAsal = new TextBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.BackgroundImage = Properties.Resources.card;
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.Controls.Add(label3);
            panel1.Controls.Add(textBoxAsal);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(textBoxUmur);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(textBoxNama);
            panel1.Location = new Point(59, 39);
            panel1.Name = "panel1";
            panel1.Size = new Size(476, 506);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Transparent;
            panel2.BackgroundImage = Properties.Resources.aku_unej;
            panel2.BackgroundImageLayout = ImageLayout.Zoom;
            panel2.Location = new Point(646, 74);
            panel2.Name = "panel2";
            panel2.Size = new Size(300, 227);
            panel2.TabIndex = 1;
            // 
            // btnSimpan
            // 
            btnSimpan.BackColor = Color.Green;
            btnSimpan.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSimpan.ForeColor = Color.White;
            btnSimpan.Location = new Point(663, 345);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new Size(265, 82);
            btnSimpan.TabIndex = 2;
            btnSimpan.Text = "Simpan";
            btnSimpan.UseVisualStyleBackColor = false;
            btnSimpan.Click += btnSimpan_Click;
            // 
            // btnBatal
            // 
            btnBatal.BackColor = Color.Red;
            btnBatal.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBatal.ForeColor = Color.White;
            btnBatal.Location = new Point(664, 463);
            btnBatal.Name = "btnBatal";
            btnBatal.Size = new Size(265, 82);
            btnBatal.TabIndex = 3;
            btnBatal.Text = "Batal";
            btnBatal.UseVisualStyleBackColor = false;
            btnBatal.Click += btnBatal_Click;
            // 
            // textBoxNama
            // 
            textBoxNama.Location = new Point(42, 141);
            textBoxNama.Name = "textBoxNama";
            textBoxNama.Size = new Size(391, 31);
            textBoxNama.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(42, 98);
            label1.Name = "label1";
            label1.Size = new Size(68, 28);
            label1.TabIndex = 1;
            label1.Text = "Nama";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(43, 216);
            label2.Name = "label2";
            label2.Size = new Size(64, 28);
            label2.TabIndex = 3;
            label2.Text = "Umur";
            // 
            // textBoxUmur
            // 
            textBoxUmur.Location = new Point(43, 259);
            textBoxUmur.Name = "textBoxUmur";
            textBoxUmur.Size = new Size(391, 31);
            textBoxUmur.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(42, 337);
            label3.Name = "label3";
            label3.Size = new Size(52, 28);
            label3.TabIndex = 5;
            label3.Text = "Asal";
            // 
            // textBoxAsal
            // 
            textBoxAsal.Location = new Point(42, 380);
            textBoxAsal.Name = "textBoxAsal";
            textBoxAsal.Size = new Size(391, 31);
            textBoxAsal.TabIndex = 4;
            // 
            // FormInputUser
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.bg;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1039, 598);
            Controls.Add(btnBatal);
            Controls.Add(btnSimpan);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "FormInputUser";
            Text = "FormInputUser";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Button btnSimpan;
        private Button btnBatal;
        private Label label3;
        private TextBox textBoxAsal;
        private Label label2;
        private TextBox textBoxUmur;
        private Label label1;
        private TextBox textBoxNama;
    }
}