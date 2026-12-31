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
    public partial class FrmEntryDataKadang : Form
    {
        private readonly KandangController _controller = new KandangController();
        private readonly bool _isNewData;

        #region Initialization - Constructor Tambah & Ubah
        // Constructor 1: Dipanggil saat TAMBAH data baru
        public FrmEntryDataKadang()
        {
            InitializeComponent();
            _isNewData = true;
            lblTitle.Text = "Tambah Kandang";

            if (cmbStatusKandang.Items.Count > 0)
                cmbStatusKandang.SelectedIndex = 0; // Default ke "Aktif"

            btnSimpan.Click += BtnSimpan_Click;
            btnBatal.Click += (s, e) => this.Close();
        }

        // Constructor 2: Dipanggil saat UBAH data yang sudah ada
        public FrmEntryDataKadang(Kandang kandang) : this()
        {
            _isNewData = false;
            lblTitle.Text = "Ubah Kandang";

            // Isi kontrol dengan data lama & kunci ID_Kandang
            txtIdKandang.Text = kandang.ID_Kandang;
            txtIdKandang.ReadOnly = true;
            cmbStatusKandang.SelectedItem = kandang.Status_Kandang;
        }
        #endregion

        #region Event Handlers - Simpan & Batal
        private void BtnSimpan_Click(object sender, EventArgs e)
        {
            try
            {
                var kandang = new Kandang
                {
                    ID_Kandang = txtIdKandang.Text.Trim(),
                    Status_Kandang = cmbStatusKandang.SelectedItem?.ToString()
                };

                int result = _isNewData
                    ? _controller.Create(kandang)
                    : _controller.Update(kandang);

                if (result > 0)
                {
                    string pesan = _isNewData ? "Data kandang berhasil ditambahkan." : "Data kandang berhasil diperbarui.";
                    MessageBox.Show(pesan, "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Beri sinyal ke FrmDataKadang bahwa penyimpanan berhasil
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        #endregion
    }
}
