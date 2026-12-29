using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using Ternak_Ayam.Config;
using Ternak_Ayam.Controller;
using Ternak_Ayam.Models.Entity;
using Ternak_Ayam.View;

namespace Ternak_Ayam
{
    public partial class CrackHelper : Form
    {
        public CrackHelper()
        {
            InitializeComponent();
        }

        private void BtnLoginC_Click(object sender, EventArgs e)
        {

            var authConttroler = new AuthController();
            string msg;

            Pegawai user = authConttroler.Login("Admin", "Admin123", out msg);
            
            UserSession.SetUser(user);

                FrmMainDashboard frmMain = new FrmMainDashboard();
                FrmLogin frmLogin = new FrmLogin();

                frmMain.Show();
                frmLogin.Hide();
            
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            UserSession.Clear();
            FrmLogin frmLogin = new FrmLogin();
            FrmMainDashboard frmMain = new FrmMainDashboard();
            frmLogin.Show();
            
            frmMain.Close();
        }
    }
}
