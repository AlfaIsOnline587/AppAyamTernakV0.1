using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ternak_Ayam.Models.Entity;
using Ternak_Ayam.Models.Repository;

namespace Ternak_Ayam.Controller
{
    public class PegawaiController
    {

        private readonly PegawaiRepository _repo;

        public PegawaiController()
        {
            _repo = new PegawaiRepository();
        }

        // READ ALL - Ambil semua pegawai
        public List<Pegawai> ReadAll()
        {
            return _repo.ReadAll();
        }

        // READ BY ID - Ambil 1 pegawai
        public Pegawai ReadById(string idPegawai)
        {
            if (string.IsNullOrWhiteSpace(idPegawai))
                return null;

            return _repo.ReadById(idPegawai.Trim());
        }

        // SEARCH - Cari pegawai berdasarkan Nama atau ID
        public List<Pegawai> ReadByNama(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return _repo.ReadAll();

            return _repo.ReadByNama(keyword.Trim());
        }

        // CREATE - Tambah pegawai baru dengan validasi
        public int Create(Pegawai p, out string message)
        {
            if (p == null)
            {
                message = "Data pegawai tidak boleh kosong.";
                return 0;
            }

            if (string.IsNullOrWhiteSpace(p.ID_Pegawai))
            {
                message = "ID Pegawai harus diisi.";
                return 0;
            }

            if (string.IsNullOrWhiteSpace(p.Nama))
            {
                message = "Nama Pegawai harus diisi.";
                return 0;
            }

            if (p.Jabatan != "Admin" && p.Jabatan != "Pegawai")
            {
                message = "Jabatan harus bernilai 'Admin' atau 'Pegawai'.";
                return 0;
            }

            if (string.IsNullOrWhiteSpace(p.Password))
            {
                message = "Password harus diisi.";
                return 0;
            }

            try
            {
                // Cek duplikat ID
                if (_repo.ReadById(p.ID_Pegawai.Trim()) != null)
                {
                    message = "ID Pegawai sudah terdaftar.";
                    return 0;
                }

                p.ID_Pegawai = p.ID_Pegawai.Trim();
                p.Nama = p.Nama.Trim();

                int result = _repo.Create(p);
                message = result > 0 ? "Data pegawai berhasil disimpan." : "Data pegawai gagal disimpan.";
                return result;
            }
            catch (Exception ex)
            {
                message = "Terjadi kesalahan: " + ex.Message;
                return 0;
            }
        }

        // UPDATE - Ubah data pegawai dengan validasi
        public int Update(Pegawai p, out string message)
        {
            if (p == null || string.IsNullOrWhiteSpace(p.ID_Pegawai))
            {
                message = "ID Pegawai harus diisi.";
                return 0;
            }

            if (string.IsNullOrWhiteSpace(p.Nama))
            {
                message = "Nama Pegawai harus diisi.";
                return 0;
            }

            if (p.Jabatan != "Admin" && p.Jabatan != "Pegawai")
            {
                message = "Jabatan harus bernilai 'Admin' atau 'Pegawai'.";
                return 0;
            }

            if (string.IsNullOrWhiteSpace(p.Password))
            {
                message = "Password harus diisi.";
                return 0;
            }

            try
            {
                p.ID_Pegawai = p.ID_Pegawai.Trim();
                p.Nama = p.Nama.Trim();

                int result = _repo.Update(p);
                message = result > 0 ? "Data pegawai berhasil diperbarui." : "Data pegawai tidak ditemukan atau gagal diperbarui.";
                return result;
            }
            catch (Exception ex)
            {
                message = "Terjadi kesalahan: " + ex.Message;
                return 0;
            }
        }

        // DELETE - Hapus pegawai
        public int Delete(string idPegawai, out string message)
        {
            if (string.IsNullOrWhiteSpace(idPegawai))
            {
                message = "Pilih data pegawai yang akan dihapus.";
                return 0;
            }

            try
            {
                int result = _repo.Delete(idPegawai.Trim());
                message = result > 0 ? "Data pegawai berhasil dihapus." : "Data pegawai gagal dihapus.";
                return result;
            }
            catch (Exception ex)
            {
                message = "Terjadi kesalahan: " + ex.Message;
                return 0;
            }
        }
    }
}
