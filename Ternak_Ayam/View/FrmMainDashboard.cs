using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Ternak_Ayam.View.Ayam;
using Ternak_Ayam.View.Kadang;
using Ternak_Ayam.View.Admin;

namespace Ternak_Ayam.View
{
    public partial class FrmMainDashboard : Form
    {
        private FrmLogin frmLogin;
      
        public FrmMainDashboard()
        {
            InitializeComponent();
            frmLogin = new FrmLogin();
            Tampilan(new FrmBeranda());
        
        }

        private void Tampilan(Form Contents)
        {
            PnlContent.Controls.Clear();
            Contents.TopLevel = false;
            Contents.FormBorderStyle = FormBorderStyle.None;
            Contents.Dock = DockStyle.Fill;

            PnlContent.Controls.Add(Contents);
            Contents.Show();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            DialogResult LogoutKomfimasi = MessageBox.Show("yakin ingin Logout?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (LogoutKomfimasi == DialogResult.Yes)
            {
                frmLogin.Show();
                this.Close();
            }

        }
        private void BtnBeranda_Click(object sender, EventArgs e)
        {
            Tampilan(new FrmBeranda());
        }

        private void BtnDataAyam_Click(object sender, EventArgs e)
        {
            Tampilan(new FrmDataAyam());
        }

        private void BtnKandang_Click(object sender, EventArgs e)
        {
            Tampilan(new FrmDataKadang());
        }

        private void BtnPegawai_Click(object sender, EventArgs e)
        {
            Tampilan(new FrmDataPegawai());
        }

        private void BtnRiwayatAkses_Click(object sender, EventArgs e)
        {
            Tampilan(new FrmRiwayatAkses());
        }

        private void BtnBackupData_Click(object sender, EventArgs e)
        {
            Tampilan(new FrmBackupData());
        }

      
    }
}
