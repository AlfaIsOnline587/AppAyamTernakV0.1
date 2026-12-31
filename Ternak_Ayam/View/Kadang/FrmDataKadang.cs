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
        private readonly KandangController kandangController = new KandangController();

        #region Initialization - Constructor & Form Load
        public FrmDataKadang()
        {
            InitializeComponent();

            dgvKandang.AutoGenerateColumns = false;

            if (cmbStatusKandang.Items.Count > 0)
            {
                cmbStatusKandang.SelectedIndex = 0;
            }

            this.Load += FrmDataKadang_Load;
        }

        private void FrmDataKadang_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        #endregion

        #region Helper - Load Data & Refresh Tabel
        private void LoadData()
        {
            string idkandang = textBox1.Text.Trim();
            string statuskandang = cmbStatusKandang.SelectedItem?.ToString() ?? "Semua";

            dgvKandang.DataSource = null;

            if (string.IsNullOrWhiteSpace(idkandang) && statuskandang == "Semua")
            {
                dgvKandang.DataSource = kandangController.GetAll();
            }
            else
            {
                dgvKandang.DataSource = kandangController.SearchKandang(idkandang, statuskandang);
            }
        }
        #endregion

        private void BtnCariKandang_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
   
            using (var frmEntry = new FrmEntryDataKadang())
            {
                if (frmEntry.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvKandang.CurrentRow == null)
            {
                MessageBox.Show("Pilih data kandang yang akan diubah terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var kandangTerpilih = new Kandang
            {
                ID_Kandang = dgvKandang.CurrentRow.Cells["colIdKandang"].Value?.ToString(),
                Status_Kandang = dgvKandang.CurrentRow.Cells["colStatusKandang"].Value?.ToString()
            };

            using (var frmEntry = new FrmEntryDataKadang(kandangTerpilih))
            {
                if (frmEntry.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvKandang.CurrentRow == null)
            {
                MessageBox.Show("Pilih baris kandang yang akan dihapus terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string idKandang = dgvKandang.CurrentRow.Cells["colIdKandang"].Value?.ToString();

            var konfirmasi = MessageBox.Show($"Yakin ingin menghapus kandang {idKandang}?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (konfirmasi == DialogResult.Yes)
            {
                try
                {
                    int result = kandangController.Delete(idKandang);
                    if (result > 0)
                    {
                        MessageBox.Show("Data kandang berhasil dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

    }
}