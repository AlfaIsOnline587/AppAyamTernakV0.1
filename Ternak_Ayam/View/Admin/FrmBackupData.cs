using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Ternak_Ayam.Config;

namespace Ternak_Ayam.View.Admin
{
    public partial class FrmBackupData : Form
    {
        public FrmBackupData()
        {
            InitializeComponent();

            btnBrowseBackup.Click += btnBrowseBackup_Click;
            btnBrowseRestore.Click += btnBrowseRestore_Click;

            btnBackup.Click += btnBackup_Click;
            btnRestore.Click += btnRestore_Click;
        }

        private void btnBrowseRestore_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Pilih File Backup Database";
                dialog.Filter = "SQLite Database (*.db)|*.db";

                dialog.InitialDirectory =
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.MyDocuments);

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtRestorePath.Text = dialog.FileName;

                    lblStatus.Text = "File backup dipilih:\n" +
                                     dialog.FileName;
                }
            }
        }

        private void btnBrowseBackup_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Pilih Lokasi Penyimpanan Backup";
                dialog.Filter = "SQLite Database (*.db)|*.db";
                dialog.FileName = "Backup_TernakAyam_" +
                    DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".db";

                dialog.InitialDirectory =
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.MyDocuments);

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtBackupPath.Text = dialog.FileName;

                    lblStatus.Text = "Lokasi backup dipilih:\n" +
                                     dialog.FileName;
                }
            }
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            try
            {
                string tujuan = txtBackupPath.Text.Trim();

                if (string.IsNullOrWhiteSpace(tujuan))
                {
                    MessageBox.Show("Silakan pilih lokasi penyimpanan backup!");
                    return;
                }

                if (File.Exists(tujuan))
                {
                    DialogResult hasil = MessageBox.Show(
                        "File sudah ada. Apakah ingin menggantinya?",
                        "Konfirmasi",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (hasil != DialogResult.Yes)
                        return;
                }

                using (SQLiteConnection conn =
                    DbConnetion.GetOpenConnection())
                using (SQLiteConnection backupConn =
                    new SQLiteConnection(
                        "Data Source=" + tujuan + ";Version=3;"))
                {
                    backupConn.Open();

                    conn.BackupDatabase(
                        backupConn, "main", "main", -1, null, 0);
                }

                lblStatus.Text = "Backup berhasil!\nLokasi: " + tujuan;

                lblLastBackup.Text =
                    "Backup terakhir: " +
                    DateTime.Now.ToString("dd/MM/yyyy HH:mm");

                MessageBox.Show(
                    "Database berhasil di-backup!",
                    "Berhasil",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Backup gagal: " + ex.Message);
            }
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            try
            {
                string sumber = txtRestorePath.Text.Trim();

                if (string.IsNullOrWhiteSpace(sumber) ||
                    !File.Exists(sumber))
                {
                    MessageBox.Show("Silakan pilih file backup yang valid!");
                    return;
                }

                if (string.Equals(
                    Path.GetFullPath(sumber),
                    Path.GetFullPath(DbConnetion.DatabasePath),
                    StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("File backup tidak boleh sama dengan database utama!");
                    return;
                }

                DialogResult konfirmasi = MessageBox.Show(
                    "Apakah Anda yakin ingin melakukan restore?\n\n" +
                    "Data database saat ini akan diganti.",
                    "Konfirmasi Restore",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (konfirmasi != DialogResult.Yes)
                    return;

                // Validasi file SQLite
                using (SQLiteConnection testConn =
                    new SQLiteConnection(
                        "Data Source=" + sumber + ";Version=3;"))
                {
                    testConn.Open();

                    using (SQLiteCommand cmd =
                        new SQLiteCommand("PRAGMA integrity_check;", testConn))
                    {
                        string hasil = Convert.ToString(cmd.ExecuteScalar());

                        if (hasil != "ok")
                            throw new Exception("File backup tidak valid.");
                    }
                }

                // Pastikan seluruh koneksi database aplikasi ditutup.
                DbConnetion.ResetPool();

                File.Copy(
                    sumber,
                    DbConnetion.DatabasePath,
                    true);

                DbConnetion.InitializeDatabase();

                lblStatus.Text =
                    "Restore database berhasil!\nSilakan restart aplikasi.";

                MessageBox.Show(
                    "Restore database berhasil!\nSilakan restart aplikasi.",
                    "Berhasil",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Restore gagal: " + ex.Message);
            }
        }
    }
}
