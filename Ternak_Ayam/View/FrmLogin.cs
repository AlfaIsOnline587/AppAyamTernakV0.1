using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Ternak_Ayam.Config;
using Ternak_Ayam.Controller;
using Ternak_Ayam.Models.Entity;

namespace Ternak_Ayam.View
{
    public partial class FrmLogin : Form
    {
         
       
        public FrmLogin()
        {
            InitializeComponent();
           
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                var authConttroler = new AuthController();
                string msg;

                Pegawai user = authConttroler.Login(TxtName.Text, TxtPassword.Text, out msg);
                if (user != null)
                {
                    UserSession.SetUser(user);
                    authConttroler.CatatAkses(user.ID_Pegawai);
                    FrmMainDashboard frmMain = new FrmMainDashboard();
                    frmMain.Show();
                    this.Hide();
                }
                else
                {
                    // Data pegawai tidak ditemukan / ID atau Password salah
                    MessageBox.Show(msg, "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    TxtPassword.Clear();
                    TxtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                // Tangani error tak terduga (misalnya database terkunci atau error saat membuka form)
                MessageBox.Show(
                    "Terjadi kesalahan saat proses login:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }



        }


    }
}
