namespace Ternak_Ayam.View.Admin
{
    partial class FrmEntryDataPegawai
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

            private void InitializeComponent()
            {
                this.pnlHeader = new System.Windows.Forms.Panel();
                this.lblSubtitle = new System.Windows.Forms.Label();
                this.lblTitle = new System.Windows.Forms.Label();
                this.lblIdPegawai = new System.Windows.Forms.Label();
                this.txtIdPegawai = new System.Windows.Forms.TextBox();
                this.lblNama = new System.Windows.Forms.Label();
                this.txtNama = new System.Windows.Forms.TextBox();
                this.lblJabatan = new System.Windows.Forms.Label();
                this.cmbJabatan = new System.Windows.Forms.ComboBox();
                this.lblNoHp = new System.Windows.Forms.Label();
                this.txtNoHp = new System.Windows.Forms.TextBox();
                this.lblPassword = new System.Windows.Forms.Label();
                this.txtPassword = new System.Windows.Forms.TextBox();
                this.btnSimpan = new System.Windows.Forms.Button();
                this.btnBatal = new System.Windows.Forms.Button();
                this.pnlHeader.SuspendLayout();
                this.SuspendLayout();
                // 
                // pnlHeader
                // 
                this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(47)))));
                this.pnlHeader.Controls.Add(this.lblSubtitle);
                this.pnlHeader.Controls.Add(this.lblTitle);
                this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
                this.pnlHeader.Location = new System.Drawing.Point(0, 0);
                this.pnlHeader.Name = "pnlHeader";
                this.pnlHeader.Size = new System.Drawing.Size(420, 68);
                this.pnlHeader.TabIndex = 0;
                // 
                // lblTitle
                // 
                this.lblTitle.AutoSize = true;
                this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.lblTitle.ForeColor = System.Drawing.Color.White;
                this.lblTitle.Location = new System.Drawing.Point(20, 12);
                this.lblTitle.Name = "lblTitle";
                this.lblTitle.Size = new System.Drawing.Size(134, 25);
                this.lblTitle.TabIndex = 0;
                this.lblTitle.Text = "Entry Pegawai";
                // 
                // lblSubtitle
                // 
                this.lblSubtitle.AutoSize = true;
                this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(205)))));
                this.lblSubtitle.Location = new System.Drawing.Point(22, 38);
                this.lblSubtitle.Name = "lblSubtitle";
                this.lblSubtitle.Size = new System.Drawing.Size(218, 15);
                this.lblSubtitle.TabIndex = 1;
                this.lblSubtitle.Text = "Isi data pegawai dengan lengkap dan benar";
                // 
                // lblIdPegawai
                // 
                this.lblIdPegawai.AutoSize = true;
                this.lblIdPegawai.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.lblIdPegawai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
                this.lblIdPegawai.Location = new System.Drawing.Point(24, 86);
                this.lblIdPegawai.Name = "lblIdPegawai";
                this.lblIdPegawai.Size = new System.Drawing.Size(76, 17);
                this.lblIdPegawai.TabIndex = 1;
                this.lblIdPegawai.Text = "ID Pegawai";
                // 
                // txtIdPegawai
                // 
                this.txtIdPegawai.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
                this.txtIdPegawai.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
                this.txtIdPegawai.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.txtIdPegawai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
                this.txtIdPegawai.Location = new System.Drawing.Point(26, 106);
                this.txtIdPegawai.Name = "txtIdPegawai";
                this.txtIdPegawai.Size = new System.Drawing.Size(368, 26);
                this.txtIdPegawai.TabIndex = 0;
                // 
                // lblNama
                // 
                this.lblNama.AutoSize = true;
                this.lblNama.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.lblNama.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
                this.lblNama.Location = new System.Drawing.Point(24, 144);
                this.lblNama.Name = "lblNama";
                this.lblNama.Size = new System.Drawing.Size(44, 17);
                this.lblNama.TabIndex = 2;
                this.lblNama.Text = "Nama";
                // 
                // txtNama
                // 
                this.txtNama.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
                this.txtNama.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
                this.txtNama.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.txtNama.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
                this.txtNama.Location = new System.Drawing.Point(26, 164);
                this.txtNama.Name = "txtNama";
                this.txtNama.Size = new System.Drawing.Size(368, 26);
                this.txtNama.TabIndex = 1;
                // 
                // lblJabatan
                // 
                this.lblJabatan.AutoSize = true;
                this.lblJabatan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.lblJabatan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
                this.lblJabatan.Location = new System.Drawing.Point(24, 202);
                this.lblJabatan.Name = "lblJabatan";
                this.lblJabatan.Size = new System.Drawing.Size(55, 17);
                this.lblJabatan.TabIndex = 3;
                this.lblJabatan.Text = "Jabatan";
                // 
                // cmbJabatan
                // 
                this.cmbJabatan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
                this.cmbJabatan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
                this.cmbJabatan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                this.cmbJabatan.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.cmbJabatan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
                this.cmbJabatan.FormattingEnabled = true;
                this.cmbJabatan.Items.AddRange(new object[] {
            "Admin",
            "Pegawai"});
                this.cmbJabatan.Location = new System.Drawing.Point(26, 222);
                this.cmbJabatan.Name = "cmbJabatan";
                this.cmbJabatan.Size = new System.Drawing.Size(368, 27);
                this.cmbJabatan.TabIndex = 2;
                // 
                // lblNoHp
                // 
                this.lblNoHp.AutoSize = true;
                this.lblNoHp.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.lblNoHp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
                this.lblNoHp.Location = new System.Drawing.Point(24, 261);
                this.lblNoHp.Name = "lblNoHp";
                this.lblNoHp.Size = new System.Drawing.Size(51, 17);
                this.lblNoHp.TabIndex = 4;
                this.lblNoHp.Text = "No. HP";
                // 
                // txtNoHp
                // 
                this.txtNoHp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
                this.txtNoHp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
                this.txtNoHp.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.txtNoHp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
                this.txtNoHp.Location = new System.Drawing.Point(26, 281);
                this.txtNoHp.Name = "txtNoHp";
                this.txtNoHp.Size = new System.Drawing.Size(368, 26);
                this.txtNoHp.TabIndex = 3;
                // 
                // lblPassword
                // 
                this.lblPassword.AutoSize = true;
                this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
                this.lblPassword.Location = new System.Drawing.Point(24, 319);
                this.lblPassword.Name = "lblPassword";
                this.lblPassword.Size = new System.Drawing.Size(67, 17);
                this.lblPassword.TabIndex = 5;
                this.lblPassword.Text = "Password";
                // 
                // txtPassword
                // 
                this.txtPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
                this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
                this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
                this.txtPassword.Location = new System.Drawing.Point(26, 339);
                this.txtPassword.Name = "txtPassword";
                this.txtPassword.PasswordChar = '*';
                this.txtPassword.Size = new System.Drawing.Size(368, 26);
                this.txtPassword.TabIndex = 4;
                this.txtPassword.UseSystemPasswordChar = true;
                // 
                // btnSimpan
                // 
                this.btnSimpan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(47)))));
                this.btnSimpan.Cursor = System.Windows.Forms.Cursors.Hand;
                this.btnSimpan.FlatAppearance.BorderSize = 0;
                this.btnSimpan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(82)))), ((int)(((byte)(66)))));
                this.btnSimpan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                this.btnSimpan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.btnSimpan.ForeColor = System.Drawing.Color.White;
                this.btnSimpan.Location = new System.Drawing.Point(202, 388);
                this.btnSimpan.Name = "btnSimpan";
                this.btnSimpan.Size = new System.Drawing.Size(96, 36);
                this.btnSimpan.TabIndex = 5;
                this.btnSimpan.Text = "Simpan";
                this.btnSimpan.UseVisualStyleBackColor = false;
                // 
                // btnBatal
                // 
                this.btnBatal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
                this.btnBatal.Cursor = System.Windows.Forms.Cursors.Hand;
                this.btnBatal.FlatAppearance.BorderSize = 0;
                this.btnBatal.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
                this.btnBatal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                this.btnBatal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.btnBatal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
                this.btnBatal.Location = new System.Drawing.Point(306, 388);
                this.btnBatal.Name = "btnBatal";
                this.btnBatal.Size = new System.Drawing.Size(88, 36);
                this.btnBatal.TabIndex = 6;
                this.btnBatal.Text = "Batal";
                this.btnBatal.UseVisualStyleBackColor = false;
                // 
                // FrmEntryPegawai
                // 
                this.AcceptButton = this.btnSimpan;
                this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
                this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
                this.BackColor = System.Drawing.Color.White;
                this.CancelButton = this.btnBatal;
                this.ClientSize = new System.Drawing.Size(420, 446);
                this.Controls.Add(this.btnBatal);
                this.Controls.Add(this.btnSimpan);
                this.Controls.Add(this.txtPassword);
                this.Controls.Add(this.lblPassword);
                this.Controls.Add(this.txtNoHp);
                this.Controls.Add(this.lblNoHp);
                this.Controls.Add(this.cmbJabatan);
                this.Controls.Add(this.lblJabatan);
                this.Controls.Add(this.txtNama);
                this.Controls.Add(this.lblNama);
                this.Controls.Add(this.txtIdPegawai);
                this.Controls.Add(this.lblIdPegawai);
                this.Controls.Add(this.pnlHeader);
                this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
                this.MaximizeBox = false;
                this.MinimizeBox = false;
                this.Name = "FrmEntryPegawai";
                this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
                this.Text = "Entry Pegawai";
                this.pnlHeader.ResumeLayout(false);
                this.pnlHeader.PerformLayout();
                this.ResumeLayout(false);
                this.PerformLayout();

            }

            #endregion

            private System.Windows.Forms.Panel pnlHeader;
            private System.Windows.Forms.Label lblTitle;
            private System.Windows.Forms.Label lblSubtitle;
            private System.Windows.Forms.Label lblIdPegawai;
            private System.Windows.Forms.TextBox txtIdPegawai;
            private System.Windows.Forms.Label lblNama;
            private System.Windows.Forms.TextBox txtNama;
            private System.Windows.Forms.Label lblJabatan;
            private System.Windows.Forms.ComboBox cmbJabatan;
            private System.Windows.Forms.Label lblNoHp;
            private System.Windows.Forms.TextBox txtNoHp;
            private System.Windows.Forms.Label lblPassword;
            private System.Windows.Forms.TextBox txtPassword;
            private System.Windows.Forms.Button btnSimpan;
            private System.Windows.Forms.Button btnBatal;
        }
  
}