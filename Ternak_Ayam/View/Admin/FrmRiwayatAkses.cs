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

namespace Ternak_Ayam.View.Admin
{
    public partial class FrmRiwayatAkses : Form
    {
        public FrmRiwayatAkses()
        {
            InitializeComponent();
            InisialisasiListView();
        }

        private void InisialisasiListView()
        {
            var datariwayatakses = new AuthController();

            List<RiwayatAkses> daftarriwayatakses = datariwayatakses.ReadAll();


            dgvRiwayat.DataSource = null;
            dgvRiwayat.DataSource = daftarriwayatakses;

        }

    }
}
