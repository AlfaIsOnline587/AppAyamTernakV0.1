namespace Ternak_Ayam.View.Kadang
{
    partial class FrmEntryDataKadang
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
                this.lblIdKandang = new System.Windows.Forms.Label();
                this.txtIdKandang = new System.Windows.Forms.TextBox();
                this.lblStatusKandang = new System.Windows.Forms.Label();
                this.cmbStatusKandang = new System.Windows.Forms.ComboBox();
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
                this.pnlHeader.Size = new System.Drawing.Size(400, 68);
                this.pnlHeader.TabIndex = 0;
                // 
                // lblTitle
                // 
                this.lblTitle.AutoSize = true;
                this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.lblTitle.ForeColor = System.Drawing.Color.White;
                this.lblTitle.Location = new System.Drawing.Point(20, 12);
                this.lblTitle.Name = "lblTitle";
                this.lblTitle.Size = new System.Drawing.Size(138, 25);
                this.lblTitle.TabIndex = 0;
                this.lblTitle.Text = "Entry Kandang";
                // 
                // lblSubtitle
                // 
                this.lblSubtitle.AutoSize = true;
                this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(205)))));
                this.lblSubtitle.Location = new System.Drawing.Point(22, 38);
                this.lblSubtitle.Name = "lblSubtitle";
                this.lblSubtitle.Size = new System.Drawing.Size(193, 15);
                this.lblSubtitle.TabIndex = 1;
                this.lblSubtitle.Text = "Tambahkan atau perbarui data kandang";
                // 
                // lblIdKandang
                // 
                this.lblIdKandang.AutoSize = true;
                this.lblIdKandang.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.lblIdKandang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
                this.lblIdKandang.Location = new System.Drawing.Point(24, 88);
                this.lblIdKandang.Name = "lblIdKandang";
                this.lblIdKandang.Size = new System.Drawing.Size(79, 17);
                this.lblIdKandang.TabIndex = 1;
                this.lblIdKandang.Text = "ID Kandang";
                // 
                // txtIdKandang
                // 
                this.txtIdKandang.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
                this.txtIdKandang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
                this.txtIdKandang.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.txtIdKandang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
                this.txtIdKandang.Location = new System.Drawing.Point(26, 108);
                this.txtIdKandang.Name = "txtIdKandang";
                this.txtIdKandang.Size = new System.Drawing.Size(348, 26);
                this.txtIdKandang.TabIndex = 0;
                // 
                // lblStatusKandang
                // 
                this.lblStatusKandang.AutoSize = true;
                this.lblStatusKandang.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.lblStatusKandang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
                this.lblStatusKandang.Location = new System.Drawing.Point(24, 150);
                this.lblStatusKandang.Name = "lblStatusKandang";
                this.lblStatusKandang.Size = new System.Drawing.Size(106, 17);
                this.lblStatusKandang.TabIndex = 2;
                this.lblStatusKandang.Text = "Status Kandang";
                // 
                // cmbStatusKandang
                // 
                this.cmbStatusKandang.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
                this.cmbStatusKandang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
                this.cmbStatusKandang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                this.cmbStatusKandang.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.cmbStatusKandang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
                this.cmbStatusKandang.FormattingEnabled = true;
                this.cmbStatusKandang.Items.AddRange(new object[] {
            "Aktif",
            "Kosong",
            "Perbaikan"});
                this.cmbStatusKandang.Location = new System.Drawing.Point(26, 170);
                this.cmbStatusKandang.Name = "cmbStatusKandang";
                this.cmbStatusKandang.Size = new System.Drawing.Size(348, 27);
                this.cmbStatusKandang.TabIndex = 1;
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
                this.btnSimpan.Location = new System.Drawing.Point(182, 224);
                this.btnSimpan.Name = "btnSimpan";
                this.btnSimpan.Size = new System.Drawing.Size(96, 36);
                this.btnSimpan.TabIndex = 2;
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
                this.btnBatal.Location = new System.Drawing.Point(286, 224);
                this.btnBatal.Name = "btnBatal";
                this.btnBatal.Size = new System.Drawing.Size(88, 36);
                this.btnBatal.TabIndex = 3;
                this.btnBatal.Text = "Batal";
                this.btnBatal.UseVisualStyleBackColor = false;
                // 
                // FrmEntryKadang
                // 
                this.AcceptButton = this.btnSimpan;
                this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
                this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
                this.BackColor = System.Drawing.Color.White;
                this.CancelButton = this.btnBatal;
                this.ClientSize = new System.Drawing.Size(400, 282);
                this.Controls.Add(this.btnBatal);
                this.Controls.Add(this.btnSimpan);
                this.Controls.Add(this.cmbStatusKandang);
                this.Controls.Add(this.lblStatusKandang);
                this.Controls.Add(this.txtIdKandang);
                this.Controls.Add(this.lblIdKandang);
                this.Controls.Add(this.pnlHeader);
                this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
                this.MaximizeBox = false;
                this.MinimizeBox = false;
                this.Name = "FrmEntryKadang";
                this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
                this.Text = "Entry Kandang";
                this.pnlHeader.ResumeLayout(false);
                this.pnlHeader.PerformLayout();
                this.ResumeLayout(false);
                this.PerformLayout();

            }

            #endregion

            private System.Windows.Forms.Panel pnlHeader;
            private System.Windows.Forms.Label lblTitle;
            private System.Windows.Forms.Label lblSubtitle;
            private System.Windows.Forms.Label lblIdKandang;
            private System.Windows.Forms.TextBox txtIdKandang;
            private System.Windows.Forms.Label lblStatusKandang;
            private System.Windows.Forms.ComboBox cmbStatusKandang;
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