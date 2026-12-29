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
using Ternak_Ayam.Config;
using Ternak_Ayam.View.Admin;
using Ternak_Ayam.View.Ayam;
using Ternak_Ayam.View.Kadang;

namespace Ternak_Ayam.View
{
    public partial class FrmMainDashboard : Form
    {
        private FrmLogin frmLogin;
      
        public FrmMainDashboard()
        {
            InitializeComponent();
            Tampilan(new FrmBeranda());

            if (UserSession.IsLoggedIn)
            {
                LblPegawai.Text = UserSession.CurrentUser.Nama;

                // membatasi akses 
                if (UserSession.CurrentUser.Jabatan != "Admin")
                {
                    BtnBackupData.Enabled = false;
                    BtnPegawai.Enabled = false;
                    BtnRiwayatAkses.Enabled = false;
                }
            }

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
                UserSession.Clear();
                FrmLogin frmLogin = new FrmLogin();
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

        //fungsi crack
        private void FrmMainDashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
           
            var activeLogin = Application.OpenForms.OfType<FrmLogin>().FirstOrDefault();
            if (activeLogin == null || !activeLogin.Visible)
            {
                Application.Exit();
            }
        }


    }
}
