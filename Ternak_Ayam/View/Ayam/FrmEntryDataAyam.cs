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


namespace Ternak_Ayam.View.Ayam
{
    using Ayam = Ternak_Ayam.Models.Entity.Ayam;
    public partial class FrmEntryDataAyam : Form
    {
        private readonly AyamController _controller;
        private readonly bool _isEditMode;
        private readonly Ternak_Ayam.Models.Entity.Ayam _ayamEdit;

        // Constructor untuk CREATE (Tambah Data)
        public FrmEntryDataAyam(List<string> listIdKandang)
        {
            InitializeComponent();
            _controller = new AyamController();
            _isEditMode = false;

            IsiComboKandang(listIdKandang);

            lblTitle.Text = "Tambah Data Ayam";
            lblSubtitle.Text = "Isi detail data ayam dan kandang penempatan";
            btnSimpan.Text = "Simpan";

            // Set pilihan default agar tidak kosong
            if (cmbIdKandang.Items.Count > 0) cmbIdKandang.SelectedIndex = 0;
            cmbJenis.SelectedIndex = 0;
            cmbStatusKesehatan.SelectedIndex = 0;
            cmbJenisKelamin.SelectedIndex = 0;

            DaftarkanEvent();
        }

        // Constructor untuk UPDATE (Edit Data)
        public FrmEntryDataAyam(Ayam ayam, List<string> listIdKandang)
        {
            InitializeComponent();
            _controller = new AyamController();
            _isEditMode = true;
            _ayamEdit = ayam;

            IsiComboKandang(listIdKandang);

            lblTitle.Text = "Edit Data Ayam";
            lblSubtitle.Text = "Perbarui detail data ayam yang dipilih";
            btnSimpan.Text = "Update";

            // Isi form dengan data lama
            txtIdAyam.Text = ayam.ID_Ayam;
            txtIdAyam.ReadOnly = true; // ID (Primary Key) tidak diubah saat edit
            cmbIdKandang.SelectedItem = ayam.ID_Kandang;
            cmbJenis.SelectedItem = ayam.Jenis;
            cmbStatusKesehatan.SelectedItem = ayam.Status_kesehatan;
            txtBerat.Text = ayam.Berat.ToString();
            cmbJenisKelamin.SelectedItem = ayam.Jenis_Kelamin;

            DaftarkanEvent();
        }

        private void DaftarkanEvent()
        {
            btnSimpan.Click += btnSimpan_Click;
            btnBatal.Click += btnBatal_Click;
        }

        private void IsiComboKandang(List<string> listIdKandang)
        {
            cmbIdKandang.Items.Clear();
            if (listIdKandang != null)
            {
                foreach (var id in listIdKandang)
                {
                    cmbIdKandang.Items.Add(id);
                }
            }
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            // Validasi input berat (harus angka valid)
            if (!double.TryParse(txtBerat.Text.Trim(), out double berat))
            {
                MessageBox.Show("Berat harus berupa angka yang valid.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBerat.Focus();
                return;
            }

            if (cmbIdKandang.SelectedItem == null)
            {
                MessageBox.Show("Pilih ID Kandang terlebih dahulu.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var ayam = new Ayam
            {
                ID_Ayam = txtIdAyam.Text.Trim(),
                ID_Kandang = cmbIdKandang.SelectedItem.ToString(),
                Jenis = cmbJenis.SelectedItem?.ToString() ?? "",
                Status_kesehatan = cmbStatusKesehatan.SelectedItem?.ToString() ?? "",
                Berat = berat,
                Jenis_Kelamin = cmbJenisKelamin.SelectedItem?.ToString() ?? ""
            };

            bool berhasil;
            string pesan;

            if (_isEditMode)
            {
                berhasil = _controller.Update(ayam, out pesan);
            }
            else
            {
                berhasil = _controller.Create(ayam, out pesan);
            }

            if (berhasil)
            {
                MessageBox.Show(pesan, "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(pesan, "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
