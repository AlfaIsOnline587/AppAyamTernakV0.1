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

        private readonly PegawaiController _controller = new PegawaiController();

        #region Initialization - Constructor & Form Load
        public FrmDataPegawai()
        {
            InitializeComponent();

            // Wajib false agar kolom Password tidak ikut muncul & kolom tidak dobel
            dgvPegawai.AutoGenerateColumns = false;

            if (cmbJabatan.Items.Count > 0)
            {
                cmbJabatan.SelectedIndex = 0; // Default ke "Semua"
            }

            // Daftarkan event secara manual
            this.Load += FrmDataPegawai_Load;
            btnCariPegawai.Click += BtnCariPegawai_Click;
            textBox1.TextChanged += (s, e) => LoadData();
            cmbJabatan.SelectedIndexChanged += (s, e) => LoadData();

            BtnAdd.Click += BtnAdd_Click;
            BtnUpdate.Click += BtnUpdate_Click;
            BtnDelete.Click += BtnDelete_Click;
        }

        private void FrmDataPegawai_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        #endregion

        #region Helper - Load & Filter Data Pegawai
        private void LoadData()
        {
            string keyword = textBox1.Text.Trim();
            string jabatan = cmbJabatan.SelectedItem?.ToString() ?? "Semua";

            // Ambil data berdasarkan keyword (atau semua jika kosong)
            List<Pegawai> data = string.IsNullOrWhiteSpace(keyword)
                ? _controller.ReadAll()
                : _controller.ReadByNama(keyword);

            // Terapkan filter jabatan jika bukan "Semua"
            if (jabatan != "Semua")
            {
                data = data.Where(p => p.Jabatan == jabatan).ToList();
            }

            dgvPegawai.DataSource = null;
            dgvPegawai.DataSource = data;
        }
        #endregion

        #region Event Handlers - Pencarian & CRUD
        private void BtnCariPegawai_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            // Buka Form Entry Pegawai dalam mode Tambah
            using (var frmEntry = new FrmEntryDataPegawai())
            {
                if (frmEntry.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvPegawai.CurrentRow == null)
            {
                MessageBox.Show("Pilih data pegawai yang akan diubah terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string idPegawai = dgvPegawai.CurrentRow.Cells["colIdPegawai"].Value?.ToString();

            // Ambil data lengkap pegawai (termasuk Password) dari database lewat Controller
            Pegawai pegawaiTerpilih = _controller.ReadById(idPegawai);

            if (pegawaiTerpilih != null)
            {
                using (var frmEntry = new FrmEntryDataPegawai(pegawaiTerpilih))
                {
                    if (frmEntry.ShowDialog() == DialogResult.OK)
                    {
                        LoadData();
                    }
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPegawai.CurrentRow == null)
            {
                MessageBox.Show("Pilih baris pegawai yang akan dihapus terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string idPegawai = dgvPegawai.CurrentRow.Cells["colIdPegawai"].Value?.ToString();
            string namaPegawai = dgvPegawai.CurrentRow.Cells["colNama"].Value?.ToString();

            var konfirmasi = MessageBox.Show($"Yakin ingin menghapus pegawai '{namaPegawai}' ({idPegawai})?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (konfirmasi == DialogResult.Yes)
            {
                try
                {
                    int result = _controller.Delete(idPegawai);
                    if (result > 0)
                    {
                        MessageBox.Show("Data pegawai berhasil dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
        #endregion
    }
}

     

