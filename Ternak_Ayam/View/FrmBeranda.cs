using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Ternak_Ayam.Controller;

namespace Ternak_Ayam.View
{
    public partial class FrmBeranda : Form
    {
        public FrmBeranda()
        {
            InitializeComponent();
            InisiasiTampilanBeranda();
        }

        private void InisiasiTampilanBeranda()
        {
            var databeranda = new BerandaController();

            int totalPegawai = databeranda.GetTotalPegawai();
            lblTotalPegawai.Text = totalPegawai.ToString();
        }
    }
}
