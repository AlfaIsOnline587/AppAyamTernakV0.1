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
    public partial class FrmDataPegawai : Form
    {
       
        public FrmDataPegawai()
        {
            InitializeComponent();
            InisialisasiListView();
        }

        private void InisialisasiListView()
        {
            var datapegawai = new PegawaiController();

            List<Pegawai> daftarPegawai = datapegawai.ReadAll();

           
            dgvPegawai.DataSource = null;
            dgvPegawai.DataSource = daftarPegawai;

           
            if (dgvPegawai.Columns["Password"] != null)
            {
                dgvPegawai.Columns["Password"].Visible = false;
            }
       
    }

     
    }
}
