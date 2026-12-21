namespace Ternak_Ayam.View
{
    partial class FrmBeranda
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tlpCards = new System.Windows.Forms.TableLayoutPanel();
            this.cardAyam = new System.Windows.Forms.Panel();
            this.lblTotalAyam = new System.Windows.Forms.Label();
            this.lblTitleAyam = new System.Windows.Forms.Label();
            this.barAyam = new System.Windows.Forms.Panel();
            this.cardKandang = new System.Windows.Forms.Panel();
            this.lblTotalKandang = new System.Windows.Forms.Label();
            this.lblTitleKandang = new System.Windows.Forms.Label();
            this.barKandang = new System.Windows.Forms.Panel();
            this.cardSakit = new System.Windows.Forms.Panel();
            this.lblAyamSakit = new System.Windows.Forms.Label();
            this.lblTitleSakit = new System.Windows.Forms.Label();
            this.barSakit = new System.Windows.Forms.Panel();
            this.cardPegawai = new System.Windows.Forms.Panel();
            this.lblTotalPegawai = new System.Windows.Forms.Label();
            this.lblTitlePegawai = new System.Windows.Forms.Label();
            this.barPegawai = new System.Windows.Forms.Panel();
            this.pnlRecentCard = new System.Windows.Forms.Panel();
            this.dgvAktivitas = new System.Windows.Forms.DataGridView();
            this.colIdRiwayat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWaktuAkses = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIdPegawai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlRecentHeader = new System.Windows.Forms.Panel();
            this.lblRecentTitle = new System.Windows.Forms.Label();
            this.tlpMain.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.tlpCards.SuspendLayout();
            this.cardAyam.SuspendLayout();
            this.cardKandang.SuspendLayout();
            this.cardSakit.SuspendLayout();
            this.cardPegawai.SuspendLayout();
            this.pnlRecentCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAktivitas)).BeginInit();
            this.pnlRecentHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpMain
            // 
            this.tlpMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.tlpMain.ColumnCount = 1;
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.Controls.Add(this.pnlHeader, 0, 0);
            this.tlpMain.Controls.Add(this.tlpCards, 0, 1);
            this.tlpMain.Controls.Add(this.pnlRecentCard, 0, 2);
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Location = new System.Drawing.Point(0, 0);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.Padding = new System.Windows.Forms.Padding(20, 16, 20, 20);
            this.tlpMain.RowCount = 3;
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 126F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.Size = new System.Drawing.Size(830, 548);
            this.tlpMain.TabIndex = 0;
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeader.Location = new System.Drawing.Point(20, 16);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(790, 60);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(96, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Beranda";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubtitle.Location = new System.Drawing.Point(2, 32);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(336, 17);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Ringkasan statistik dan aktivitas terbaru peternakan ayam";
            // 
            // tlpCards
            // 
            this.tlpCards.ColumnCount = 4;
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpCards.Controls.Add(this.cardAyam, 0, 0);
            this.tlpCards.Controls.Add(this.cardKandang, 1, 0);
            this.tlpCards.Controls.Add(this.cardSakit, 2, 0);
            this.tlpCards.Controls.Add(this.cardPegawai, 3, 0);
            this.tlpCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCards.Location = new System.Drawing.Point(20, 76);
            this.tlpCards.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.tlpCards.Name = "tlpCards";
            this.tlpCards.RowCount = 1;
            this.tlpCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCards.Size = new System.Drawing.Size(790, 112);
            this.tlpCards.TabIndex = 1;
            // 
            // cardAyam
            // 
            this.cardAyam.BackColor = System.Drawing.Color.White;
            this.cardAyam.Controls.Add(this.lblTotalAyam);
            this.cardAyam.Controls.Add(this.lblTitleAyam);
            this.cardAyam.Controls.Add(this.barAyam);
            this.cardAyam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardAyam.Location = new System.Drawing.Point(0, 0);
            this.cardAyam.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.cardAyam.Name = "cardAyam";
            this.cardAyam.Size = new System.Drawing.Size(189, 112);
            this.cardAyam.TabIndex = 0;
            // 
            // barAyam
            // 
            this.barAyam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(47)))));
            this.barAyam.Dock = System.Windows.Forms.DockStyle.Top;
            this.barAyam.Location = new System.Drawing.Point(0, 0);
            this.barAyam.Name = "barAyam";
            this.barAyam.Size = new System.Drawing.Size(189, 5);
            this.barAyam.TabIndex = 0;
            // 
            // lblTitleAyam
            // 
            this.lblTitleAyam.AutoSize = true;
            this.lblTitleAyam.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleAyam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTitleAyam.Location = new System.Drawing.Point(16, 22);
            this.lblTitleAyam.Name = "lblTitleAyam";
            this.lblTitleAyam.Size = new System.Drawing.Size(78, 17);
            this.lblTitleAyam.TabIndex = 1;
            this.lblTitleAyam.Text = "Total Ayam";
            // 
            // lblTotalAyam
            // 
            this.lblTotalAyam.AutoSize = true;
            this.lblTotalAyam.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalAyam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(47)))));
            this.lblTotalAyam.Location = new System.Drawing.Point(14, 46);
            this.lblTotalAyam.Name = "lblTotalAyam";
            this.lblTotalAyam.Size = new System.Drawing.Size(37, 45);
            this.lblTotalAyam.TabIndex = 2;
            this.lblTotalAyam.Text = "0";
            // 
            // cardKandang
            // 
            this.cardKandang.BackColor = System.Drawing.Color.White;
            this.cardKandang.Controls.Add(this.lblTotalKandang);
            this.cardKandang.Controls.Add(this.lblTitleKandang);
            this.cardKandang.Controls.Add(this.barKandang);
            this.cardKandang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardKandang.Location = new System.Drawing.Point(205, 0);
            this.cardKandang.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.cardKandang.Name = "cardKandang";
            this.cardKandang.Size = new System.Drawing.Size(181, 112);
            this.cardKandang.TabIndex = 1;
            // 
            // barKandang
            // 
            this.barKandang.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(132)))), ((int)(((byte)(199)))));
            this.barKandang.Dock = System.Windows.Forms.DockStyle.Top;
            this.barKandang.Location = new System.Drawing.Point(0, 0);
            this.barKandang.Name = "barKandang";
            this.barKandang.Size = new System.Drawing.Size(181, 5);
            this.barKandang.TabIndex = 0;
            // 
            // lblTitleKandang
            // 
            this.lblTitleKandang.AutoSize = true;
            this.lblTitleKandang.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleKandang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTitleKandang.Location = new System.Drawing.Point(16, 22);
            this.lblTitleKandang.Name = "lblTitleKandang";
            this.lblTitleKandang.Size = new System.Drawing.Size(96, 17);
            this.lblTitleKandang.TabIndex = 1;
            this.lblTitleKandang.Text = "Total Kandang";
            // 
            // lblTotalKandang
            // 
            this.lblTotalKandang.AutoSize = true;
            this.lblTotalKandang.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalKandang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(132)))), ((int)(((byte)(199)))));
            this.lblTotalKandang.Location = new System.Drawing.Point(14, 46);
            this.lblTotalKandang.Name = "lblTotalKandang";
            this.lblTotalKandang.Size = new System.Drawing.Size(37, 45);
            this.lblTotalKandang.TabIndex = 2;
            this.lblTotalKandang.Text = "0";
            // 
            // cardSakit
            // 
            this.cardSakit.BackColor = System.Drawing.Color.White;
            this.cardSakit.Controls.Add(this.lblAyamSakit);
            this.cardSakit.Controls.Add(this.lblTitleSakit);
            this.cardSakit.Controls.Add(this.barSakit);
            this.cardSakit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardSakit.Location = new System.Drawing.Point(402, 0);
            this.cardSakit.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.cardSakit.Name = "cardSakit";
            this.cardSakit.Size = new System.Drawing.Size(181, 112);
            this.cardSakit.TabIndex = 2;
            // 
            // barSakit
            // 
            this.barSakit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.barSakit.Dock = System.Windows.Forms.DockStyle.Top;
            this.barSakit.Location = new System.Drawing.Point(0, 0);
            this.barSakit.Name = "barSakit";
            this.barSakit.Size = new System.Drawing.Size(181, 5);
            this.barSakit.TabIndex = 0;
            // 
            // lblTitleSakit
            // 
            this.lblTitleSakit.AutoSize = true;
            this.lblTitleSakit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleSakit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTitleSakit.Location = new System.Drawing.Point(16, 22);
            this.lblTitleSakit.Name = "lblTitleSakit";
            this.lblTitleSakit.Size = new System.Drawing.Size(76, 17);
            this.lblTitleSakit.TabIndex = 1;
            this.lblTitleSakit.Text = "Ayam Sakit";
            // 
            // lblAyamSakit
            // 
            this.lblAyamSakit.AutoSize = true;
            this.lblAyamSakit.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAyamSakit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblAyamSakit.Location = new System.Drawing.Point(14, 46);
            this.lblAyamSakit.Name = "lblAyamSakit";
            this.lblAyamSakit.Size = new System.Drawing.Size(37, 45);
            this.lblAyamSakit.TabIndex = 2;
            this.lblAyamSakit.Text = "0";
            // 
            // cardPegawai
            // 
            this.cardPegawai.BackColor = System.Drawing.Color.White;
            this.cardPegawai.Controls.Add(this.lblTotalPegawai);
            this.cardPegawai.Controls.Add(this.lblTitlePegawai);
            this.cardPegawai.Controls.Add(this.barPegawai);
            this.cardPegawai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardPegawai.Location = new System.Drawing.Point(599, 0);
            this.cardPegawai.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.cardPegawai.Name = "cardPegawai";
            this.cardPegawai.Size = new System.Drawing.Size(191, 112);
            this.cardPegawai.TabIndex = 3;
            // 
            // barPegawai
            // 
            this.barPegawai.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.barPegawai.Dock = System.Windows.Forms.DockStyle.Top;
            this.barPegawai.Location = new System.Drawing.Point(0, 0);
            this.barPegawai.Name = "barPegawai";
            this.barPegawai.Size = new System.Drawing.Size(191, 5);
            this.barPegawai.TabIndex = 0;
            // 
            // lblTitlePegawai
            // 
            this.lblTitlePegawai.AutoSize = true;
            this.lblTitlePegawai.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitlePegawai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTitlePegawai.Location = new System.Drawing.Point(16, 22);
            this.lblTitlePegawai.Name = "lblTitlePegawai";
            this.lblTitlePegawai.Size = new System.Drawing.Size(93, 17);
            this.lblTitlePegawai.TabIndex = 1;
            this.lblTitlePegawai.Text = "Total Pegawai";
            // 
            // lblTotalPegawai
            // 
            this.lblTotalPegawai.AutoSize = true;
            this.lblTotalPegawai.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPegawai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.lblTotalPegawai.Location = new System.Drawing.Point(14, 46);
            this.lblTotalPegawai.Name = "lblTotalPegawai";
            this.lblTotalPegawai.Size = new System.Drawing.Size(37, 45);
            this.lblTotalPegawai.TabIndex = 2;
            this.lblTotalPegawai.Text = "0";
            // 
            // pnlRecentCard
            // 
            this.pnlRecentCard.BackColor = System.Drawing.Color.White;
            this.pnlRecentCard.Controls.Add(this.dgvAktivitas);
            this.pnlRecentCard.Controls.Add(this.pnlRecentHeader);
            this.pnlRecentCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRecentCard.Location = new System.Drawing.Point(20, 202);
            this.pnlRecentCard.Margin = new System.Windows.Forms.Padding(0);
            this.pnlRecentCard.Name = "pnlRecentCard";
            this.pnlRecentCard.Padding = new System.Windows.Forms.Padding(1);
            this.pnlRecentCard.Size = new System.Drawing.Size(790, 326);
            this.pnlRecentCard.TabIndex = 2;
            // 
            // pnlRecentHeader
            // 
            this.pnlRecentHeader.BackColor = System.Drawing.Color.White;
            this.pnlRecentHeader.Controls.Add(this.lblRecentTitle);
            this.pnlRecentHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlRecentHeader.Location = new System.Drawing.Point(1, 1);
            this.pnlRecentHeader.Name = "pnlRecentHeader";
            this.pnlRecentHeader.Size = new System.Drawing.Size(788, 44);
            this.pnlRecentHeader.TabIndex = 0;
            // 
            // lblRecentTitle
            // 
            this.lblRecentTitle.AutoSize = true;
            this.lblRecentTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecentTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblRecentTitle.Location = new System.Drawing.Point(14, 12);
            this.lblRecentTitle.Name = "lblRecentTitle";
            this.lblRecentTitle.Size = new System.Drawing.Size(173, 20);
            this.lblRecentTitle.TabIndex = 0;
            this.lblRecentTitle.Text = "Riwayat Akses Terbaru";
            // 
            // dgvAktivitas
            // 
            this.dgvAktivitas.AllowUserToAddRows = false;
            this.dgvAktivitas.AllowUserToDeleteRows = false;
            this.dgvAktivitas.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.dgvAktivitas.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvAktivitas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAktivitas.BackgroundColor = System.Drawing.Color.White;
            this.dgvAktivitas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvAktivitas.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvAktivitas.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(47)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(47)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAktivitas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvAktivitas.ColumnHeadersHeight = 38;
            this.dgvAktivitas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvAktivitas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colIdRiwayat,
            this.colWaktuAkses,
            this.colIdPegawai});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(250)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvAktivitas.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvAktivitas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAktivitas.EnableHeadersVisualStyles = false;
            this.dgvAktivitas.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvAktivitas.Location = new System.Drawing.Point(1, 45);
            this.dgvAktivitas.MultiSelect = false;
            this.dgvAktivitas.Name = "dgvAktivitas";
            this.dgvAktivitas.ReadOnly = true;
            this.dgvAktivitas.RowHeadersVisible = false;
            this.dgvAktivitas.RowTemplate.Height = 34;
            this.dgvAktivitas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAktivitas.Size = new System.Drawing.Size(788, 280);
            this.dgvAktivitas.TabIndex = 1;
            // 
            // colIdRiwayat
            // 
            this.colIdRiwayat.DataPropertyName = "ID_Riwayat";
            this.colIdRiwayat.FillWeight = 30F;
            this.colIdRiwayat.HeaderText = "ID Riwayat";
            this.colIdRiwayat.Name = "colIdRiwayat";
            this.colIdRiwayat.ReadOnly = true;
            // 
            // colWaktuAkses
            // 
            this.colWaktuAkses.DataPropertyName = "Waktu_akses";
            this.colWaktuAkses.FillWeight = 40F;
            this.colWaktuAkses.HeaderText = "Waktu Akses";
            this.colWaktuAkses.Name = "colWaktuAkses";
            this.colWaktuAkses.ReadOnly = true;
            // 
            // colIdPegawai
            // 
            this.colIdPegawai.DataPropertyName = "ID_Pegawai";
            this.colIdPegawai.FillWeight = 30F;
            this.colIdPegawai.HeaderText = "ID Pegawai";
            this.colIdPegawai.Name = "colIdPegawai";
            this.colIdPegawai.ReadOnly = true;
            // 
            // FrmBeranda
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(830, 548);
            this.Controls.Add(this.tlpMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmBeranda";
            this.Text = "Beranda";
            this.tlpMain.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.tlpCards.ResumeLayout(false);
            this.cardAyam.ResumeLayout(false);
            this.cardAyam.PerformLayout();
            this.cardKandang.ResumeLayout(false);
            this.cardKandang.PerformLayout();
            this.cardSakit.ResumeLayout(false);
            this.cardSakit.PerformLayout();
            this.cardPegawai.ResumeLayout(false);
            this.cardPegawai.PerformLayout();
            this.pnlRecentCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAktivitas)).EndInit();
            this.pnlRecentHeader.ResumeLayout(false);
            this.pnlRecentHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.TableLayoutPanel tlpCards;
        private System.Windows.Forms.Panel cardAyam;
        private System.Windows.Forms.Panel barAyam;
        private System.Windows.Forms.Label lblTitleAyam;
        private System.Windows.Forms.Label lblTotalAyam;
        private System.Windows.Forms.Panel cardKandang;
        private System.Windows.Forms.Panel barKandang;
        private System.Windows.Forms.Label lblTitleKandang;
        private System.Windows.Forms.Label lblTotalKandang;
        private System.Windows.Forms.Panel cardSakit;
        private System.Windows.Forms.Panel barSakit;
        private System.Windows.Forms.Label lblTitleSakit;
        private System.Windows.Forms.Label lblAyamSakit;
        private System.Windows.Forms.Panel cardPegawai;
        private System.Windows.Forms.Panel barPegawai;
        private System.Windows.Forms.Label lblTitlePegawai;
        private System.Windows.Forms.Label lblTotalPegawai;
        private System.Windows.Forms.Panel pnlRecentCard;
        private System.Windows.Forms.Panel pnlRecentHeader;
        private System.Windows.Forms.Label lblRecentTitle;
        private System.Windows.Forms.DataGridView dgvAktivitas;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIdRiwayat;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWaktuAkses;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIdPegawai;
    }
}