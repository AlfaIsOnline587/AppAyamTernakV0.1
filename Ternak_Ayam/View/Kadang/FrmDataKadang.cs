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

namespace Ternak_Ayam.View.Kadang
{
    public partial class FrmDataKadang : Form
    {
        public FrmDataKadang()
        {
            InitializeComponent();
            InisialisasiListView();
        }

        private void InisialisasiListView()
        {
            var dataKandang= new KandangController();

            List<Kandang> daftarKandang = dataKandang.ReadAll();

            dgvKandang.DataSource = null;
            dgvKandang.DataSource = daftarKandang;

        }

    }
}
