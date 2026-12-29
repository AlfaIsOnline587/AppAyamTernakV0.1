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
using Ternak_Ayam.View;


namespace Ternak_Ayam.View.Ayam
{
    using Ayam = Ternak_Ayam.Models.Entity.Ayam;
    public partial class FrmDataAyam : Form
    {

        private readonly AyamController controller = new AyamController();

        private readonly KandangController kandangController = new KandangController();

        private List<string> AmbilDaftarKandang()
        {
            return kandangController.ReadAll().Select(k => k.ID_Kandang).ToList();
        }

        public FrmDataAyam()
        {
            InitializeComponent();
            

            // Set nilai awal combobox filter ke "Semua"
            cmbJenisAyam.SelectedIndex = 0;
            cmbJenisKelamin.SelectedIndex = 0;

            // Daftarkan event secara manual (jika belum diset lewat Designer)
            this.Load += FrmDataAyam_Load;
            BtnCari.Click += BtnCari_Click;
            BtnAdd.Click += BtnAdd_Click;
            BtnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
        }

        private void FrmDataAyam_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            string idAyam = textBox1.Text.Trim();
            string jenis = cmbJenisAyam.SelectedItem?.ToString() ?? "Semua";
            string kelamin = cmbJenisKelamin.SelectedItem?.ToString() ?? "Semua";

            dgvAyam.DataSource = null;

            if (string.IsNullOrWhiteSpace(idAyam) && jenis == "Semua" && kelamin == "Semua")
            {
                dgvAyam.DataSource = controller.ReadAll();
            }
            else
            {
                dgvAyam.DataSource = controller.Search(idAyam, jenis, kelamin);
            }
        }

        private void BtnCari_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmEntryDataAyam(AmbilDaftarKandang()))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    LoadData(); // Refresh DataGridView setelah berhasil simpan
                }
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvAyam.CurrentRow?.DataBoundItem is Ayam ayamTerpilih)
            {
                using (var frm = new FrmEntryDataAyam(ayamTerpilih, AmbilDaftarKandang()))
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        LoadData(); // Refresh DataGridView setelah berhasil update
                    }
                }
            }
            else
            {
                MessageBox.Show("Pilih data ayam yang ingin diubah terlebih dahulu.");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvAyam.CurrentRow == null)
            {
                MessageBox.Show("Pilih data ayam yang ingin dihapus.");
                return;
            }

            string idAyam = dgvAyam.CurrentRow.Cells["colIdAyam"].Value.ToString();
            var konfirmasi = MessageBox.Show(
                $"Hapus data ayam {idAyam}?",
                "Konfirmasi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (konfirmasi == DialogResult.Yes)
            {
                if (controller.Delete(idAyam, out string pesan))
                {
                    MessageBox.Show(pesan);
                    LoadData();
                }
                else
                {
                    MessageBox.Show(pesan);
                }
            }
        }

        private void dgvAyam_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Biarkan kosong atau gunakan sesuai kebutuhan
        }
    }
}