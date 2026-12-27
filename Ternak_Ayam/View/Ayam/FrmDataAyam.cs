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

namespace Ternak_Ayam.View.Ayam
{
    public partial class FrmDataAyam : Form
    {
        public FrmDataAyam()
        {
            InitializeComponent();
            InisialisasiListView();
        }

        private void InisialisasiListView()
        {
            var dataayam = new AyamController();

            List<Ternak_Ayam.Models.Entity.Ayam> daftarayam = dataayam.ReadAll();


            dgvAyam.DataSource = null;
            dgvAyam.DataSource = daftarayam;


           

        }

    }
}