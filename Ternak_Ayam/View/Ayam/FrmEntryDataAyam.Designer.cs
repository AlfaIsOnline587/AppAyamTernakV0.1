namespace Ternak_Ayam.View.Ayam
{
    partial class FrmEntryDataAyam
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
                this.lblIdAyam = new System.Windows.Forms.Label();
                this.txtIdAyam = new System.Windows.Forms.TextBox();
                this.lblIdKandang = new System.Windows.Forms.Label();
                this.cmbIdKandang = new System.Windows.Forms.ComboBox();
                this.lblJenis = new System.Windows.Forms.Label();
                this.cmbJenis = new System.Windows.Forms.ComboBox();
                this.lblStatus = new System.Windows.Forms.Label();
                this.cmbStatusKesehatan = new System.Windows.Forms.ComboBox();
                this.lblBerat = new System.Windows.Forms.Label();
                this.txtBerat = new System.Windows.Forms.TextBox();
                this.lblKelamin = new System.Windows.Forms.Label();
                this.cmbJenisKelamin = new System.Windows.Forms.ComboBox();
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
                this.pnlHeader.Size = new System.Drawing.Size(440, 68);
                this.pnlHeader.TabIndex = 0;
                // 
                // lblTitle
                // 
                this.lblTitle.AutoSize = true;
                this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.lblTitle.ForeColor = System.Drawing.Color.White;
                this.lblTitle.Location = new System.Drawing.Point(20, 12);
                this.lblTitle.Name = "lblTitle";
                this.lblTitle.Size = new System.Drawing.Size(111, 25);
                this.lblTitle.TabIndex = 0;
                this.lblTitle.Text = "Entry Ayam";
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
                this.lblSubtitle.Text = "Isi detail data ayam dan kandang penempatan";
                // 
                // lblIdAyam
                // 
                this.lblIdAyam.AutoSize = true;
                this.lblIdAyam.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.lblIdAyam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
                this.lblIdAyam.Location = new System.Drawing.Point(24, 86);
                this.lblIdAyam.Name = "lblIdAyam";
                this.lblIdAyam.Size = new System.Drawing.Size(60, 17);
                this.lblIdAyam.TabIndex = 1;
                this.lblIdAyam.Text = "ID Ayam";
                // 
                // txtIdAyam
                // 
                this.txtIdAyam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
                this.txtIdAyam.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
                this.txtIdAyam.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.txtIdAyam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
                this.txtIdAyam.Location = new System.Drawing.Point(26, 106);
                this.txtIdAyam.Name = "txtIdAyam";
                this.txtIdAyam.Size = new System.Drawing.Size(184, 26);
                this.txtIdAyam.TabIndex = 0;
                // 
                // lblIdKandang
                // 
                this.lblIdKandang.AutoSize = true;
                this.lblIdKandang.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.lblIdKandang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
                this.lblIdKandang.Location = new System.Drawing.Point(226, 86);
                this.lblIdKandang.Name = "lblIdKandang";
                this.lblIdKandang.Size = new System.Drawing.Size(79, 17);
                this.lblIdKandang.TabIndex = 2;
                this.lblIdKandang.Text = "ID Kandang";
                // 
                // cmbIdKandang
                // 
                this.cmbIdKandang.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
                this.cmbIdKandang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
                this.cmbIdKandang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                this.cmbIdKandang.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.cmbIdKandang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
                this.cmbIdKandang.FormattingEnabled = true;
                this.cmbIdKandang.Location = new System.Drawing.Point(228, 106);
                this.cmbIdKandang.Name = "cmbIdKandang";
                this.cmbIdKandang.Size = new System.Drawing.Size(186, 27);
                this.cmbIdKandang.TabIndex = 1;
                // 
                // lblJenis
                // 
                this.lblJenis.AutoSize = true;
                this.lblJenis.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.lblJenis.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
                this.lblJenis.Location = new System.Drawing.Point(24, 146);
                this.lblJenis.Name = "lblJenis";
                this.lblJenis.Size = new System.Drawing.Size(76, 17);
                this.lblJenis.TabIndex = 3;
                this.lblJenis.Text = "Jenis Ayam";
                // 
                // cmbJenis
                // 
                this.cmbJenis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
                this.cmbJenis.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
                this.cmbJenis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                this.cmbJenis.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.cmbJenis.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
                this.cmbJenis.FormattingEnabled = true;
                this.cmbJenis.Items.AddRange(new object[] {
            "Broiler",
            "Kampung",
            "Petelur",
            "Pejantan"});
                this.cmbJenis.Location = new System.Drawing.Point(26, 166);
                this.cmbJenis.Name = "cmbJenis";
                this.cmbJenis.Size = new System.Drawing.Size(388, 27);
                this.cmbJenis.TabIndex = 2;
                // 
                // lblStatus
                // 
                this.lblStatus.AutoSize = true;
                this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
                this.lblStatus.Location = new System.Drawing.Point(24, 206);
                this.lblStatus.Name = "lblStatus";
                this.lblStatus.Size = new System.Drawing.Size(113, 17);
                this.lblStatus.TabIndex = 4;
                this.lblStatus.Text = "Status Kesehatan";
                // 
                // cmbStatusKesehatan
                // 
                this.cmbStatusKesehatan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
                this.cmbStatusKesehatan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
                this.cmbStatusKesehatan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                this.cmbStatusKesehatan.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.cmbStatusKesehatan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
                this.cmbStatusKesehatan.FormattingEnabled = true;
                this.cmbStatusKesehatan.Items.AddRange(new object[] {
            "Sehat",
            "Sakit",
            "Karantina"});
                this.cmbStatusKesehatan.Location = new System.Drawing.Point(26, 226);
                this.cmbStatusKesehatan.Name = "cmbStatusKesehatan";
                this.cmbStatusKesehatan.Size = new System.Drawing.Size(388, 27);
                this.cmbStatusKesehatan.TabIndex = 3;
                // 
                // lblBerat
                // 
                this.lblBerat.AutoSize = true;
                this.lblBerat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.lblBerat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
                this.lblBerat.Location = new System.Drawing.Point(24, 266);
                this.lblBerat.Name = "lblBerat";
                this.lblBerat.Size = new System.Drawing.Size(67, 17);
                this.lblBerat.TabIndex = 5;
                this.lblBerat.Text = "Berat (kg)";
                // 
                // txtBerat
                // 
                this.txtBerat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
                this.txtBerat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
                this.txtBerat.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.txtBerat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
                this.txtBerat.Location = new System.Drawing.Point(26, 286);
                this.txtBerat.Name = "txtBerat";
                this.txtBerat.Size = new System.Drawing.Size(184, 26);
                this.txtBerat.TabIndex = 4;
                // 
                // lblKelamin
                // 
                this.lblKelamin.AutoSize = true;
                this.lblKelamin.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.lblKelamin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
                this.lblKelamin.Location = new System.Drawing.Point(226, 266);
                this.lblKelamin.Name = "lblKelamin";
                this.lblKelamin.Size = new System.Drawing.Size(92, 17);
                this.lblKelamin.TabIndex = 6;
                this.lblKelamin.Text = "Jenis Kelamin";
                // 
                // cmbJenisKelamin
                // 
                this.cmbJenisKelamin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
                this.cmbJenisKelamin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
                this.cmbJenisKelamin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                this.cmbJenisKelamin.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.cmbJenisKelamin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
                this.cmbJenisKelamin.FormattingEnabled = true;
                this.cmbJenisKelamin.Items.AddRange(new object[] {
            "jantan",
            "betina"});
                this.cmbJenisKelamin.Location = new System.Drawing.Point(228, 286);
                this.cmbJenisKelamin.Name = "cmbJenisKelamin";
                this.cmbJenisKelamin.Size = new System.Drawing.Size(186, 27);
                this.cmbJenisKelamin.TabIndex = 5;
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
                this.btnSimpan.Location = new System.Drawing.Point(222, 340);
                this.btnSimpan.Name = "btnSimpan";
                this.btnSimpan.Size = new System.Drawing.Size(96, 36);
                this.btnSimpan.TabIndex = 6;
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
                this.btnBatal.Location = new System.Drawing.Point(326, 340);
                this.btnBatal.Name = "btnBatal";
                this.btnBatal.Size = new System.Drawing.Size(88, 36);
                this.btnBatal.TabIndex = 7;
                this.btnBatal.Text = "Batal";
                this.btnBatal.UseVisualStyleBackColor = false;
                // 
                // FrmEntryAyam
                // 
                this.AcceptButton = this.btnSimpan;
                this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
                this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
                this.BackColor = System.Drawing.Color.White;
                this.CancelButton = this.btnBatal;
                this.ClientSize = new System.Drawing.Size(440, 398);
                this.Controls.Add(this.btnBatal);
                this.Controls.Add(this.btnSimpan);
                this.Controls.Add(this.cmbJenisKelamin);
                this.Controls.Add(this.lblKelamin);
                this.Controls.Add(this.txtBerat);
                this.Controls.Add(this.lblBerat);
                this.Controls.Add(this.cmbStatusKesehatan);
                this.Controls.Add(this.lblStatus);
                this.Controls.Add(this.cmbJenis);
                this.Controls.Add(this.lblJenis);
                this.Controls.Add(this.cmbIdKandang);
                this.Controls.Add(this.lblIdKandang);
                this.Controls.Add(this.txtIdAyam);
                this.Controls.Add(this.lblIdAyam);
                this.Controls.Add(this.pnlHeader);
                this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
                this.MaximizeBox = false;
                this.MinimizeBox = false;
                this.Name = "FrmEntryAyam";
                this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
                this.Text = "Entry Ayam";
                this.pnlHeader.ResumeLayout(false);
                this.pnlHeader.PerformLayout();
                this.ResumeLayout(false);
                this.PerformLayout();

            }

            #endregion

            private System.Windows.Forms.Panel pnlHeader;
            private System.Windows.Forms.Label lblTitle;
            private System.Windows.Forms.Label lblSubtitle;
            private System.Windows.Forms.Label lblIdAyam;
            private System.Windows.Forms.TextBox txtIdAyam;
            private System.Windows.Forms.Label lblIdKandang;
            private System.Windows.Forms.ComboBox cmbIdKandang;
            private System.Windows.Forms.Label lblJenis;
            private System.Windows.Forms.ComboBox cmbJenis;
            private System.Windows.Forms.Label lblStatus;
            private System.Windows.Forms.ComboBox cmbStatusKesehatan;
            private System.Windows.Forms.Label lblBerat;
            private System.Windows.Forms.TextBox txtBerat;
            private System.Windows.Forms.Label lblKelamin;
            private System.Windows.Forms.ComboBox cmbJenisKelamin;
            private System.Windows.Forms.Button btnSimpan;
            private System.Windows.Forms.Button btnBatal;
        

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>

        #endregion
    }
}