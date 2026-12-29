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
using Ternak_Ayam.Models.Entity;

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
            lblTotalPegawai.Text = new BerandaController().GetTotalPegawai().ToString();
            lblTotalAyam.Text = new BerandaController().GetTotalAyam().ToString();
            lblTotalKandang.Text = new BerandaController().GetTotalKandang().ToString();
            lblAyamSakit.Text=new BerandaController().GetTotalAyamSakit().ToString();

            var dataAkses = new BerandaController();

            List<RiwayatAkses> daftarRiwayatAkses = dataAkses.GetToAksesNew();
            dgvAktivitas.DataSource = null;
            dgvAktivitas.DataSource= daftarRiwayatAkses;
        }
    }
}
