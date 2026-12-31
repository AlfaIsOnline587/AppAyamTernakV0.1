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
    public partial class FrmEntryDataPegawai : Form
    {
        private readonly PegawaiController _controller = new PegawaiController();
        private readonly bool _isNewData;

        #region Initialization - Constructor Tambah & Ubah
        // Constructor 1: Dipanggil saat TAMBAH pegawai baru
        public FrmEntryDataPegawai()
        {
            InitializeComponent();
            _isNewData = true;
            lblTitle.Text = "Tambah Pegawai";

            if (cmbJabatan.Items.Count > 0)
            {
                cmbJabatan.SelectedIndex = 0; // Default ke "Admin"
            }

            btnSimpan.Click += BtnSimpan_Click;
            btnBatal.Click += (s, e) => this.Close();
        }

        // Constructor 2: Dipanggil saat UBAH pegawai yang sudah ada
        public FrmEntryDataPegawai(Pegawai pegawai) : this()
        {
            _isNewData = false;
            lblTitle.Text = "Ubah Pegawai";

            // Isi kontrol dengan data lama & kunci ID_Pegawai
            txtIdPegawai.Text = pegawai.ID_Pegawai;
            txtIdPegawai.ReadOnly = true;

            txtNama.Text = pegawai.Nama;
            cmbJabatan.SelectedItem = pegawai.Jabatan;
            txtNoHp.Text = pegawai.NO_HP ?? string.Empty;
            txtPassword.Text = pegawai.Password;
        }
        #endregion

        #region Event Handlers - Simpan & Batal
        private void BtnSimpan_Click(object sender, EventArgs e)
        {
            try
            {
                var pegawai = new Pegawai
                {
                    ID_Pegawai = txtIdPegawai.Text.Trim(),
                    Nama = txtNama.Text.Trim(),
                    Jabatan = cmbJabatan.SelectedItem?.ToString(),
                    NO_HP = string.IsNullOrWhiteSpace(txtNoHp.Text) ? null : txtNoHp.Text.Trim(),
                    Password = txtPassword.Text
                };

                int result = _isNewData
                    ? _controller.Create(pegawai)
                    : _controller.Update(pegawai);

                if (result > 0)
                {
                    string pesan = _isNewData
                        ? "Data pegawai berhasil ditambahkan."
                        : "Data pegawai berhasil diperbarui.";

                    MessageBox.Show(pesan, "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Beri sinyal OK agar FrmDataPegawai me-refresh tabel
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
