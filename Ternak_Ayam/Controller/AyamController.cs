using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ternak_Ayam.Models.Entity;
using Ternak_Ayam.Models.Repository;
using Ayam = Ternak_Ayam.Models.Entity.Ayam;

namespace Ternak_Ayam.Controller
{
    public class AyamController
    {
        private readonly AyamRepository _repo;

        public AyamController()
        {
            _repo = new AyamRepository();
        }

        // READ ALL - Ambil semua data ayam
        public List<Ayam> ReadAll()
        {
            return _repo.Search("", "", "");
        }

        // SEARCH / FILTER - Cari berdasarkan ID, jenis, dan kelamin
        public List<Ayam> Search(string idAyam, string jenis, string kelamin)
        {
            return _repo.Search(idAyam, jenis, kelamin);
        }

        // CREATE - Validasi lalu simpan data ayam baru
        public bool Create(Ayam ayam, out string pesan)
        {
            if (string.IsNullOrWhiteSpace(ayam.ID_Ayam))
            {
                pesan = "ID Ayam wajib diisi.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(ayam.ID_Kandang))
            {
                pesan = "ID Kandang wajib diisi.";
                return false;
            }

            if (ayam.Berat <= 0)
            {
                pesan = "Berat ayam harus lebih dari 0.";
                return false;
            }

            int result = _repo.Create(ayam);
            pesan = result > 0 ? "Data ayam berhasil ditambahkan." : "Gagal menambahkan data ayam.";
            return result > 0;
        }

        // UPDATE - Validasi lalu perbarui data ayam
        public bool Update(Ayam ayam, out string pesan)
        {
            if (string.IsNullOrWhiteSpace(ayam.ID_Ayam))
            {
                pesan = "ID Ayam tidak valid.";
                return false;
            }

            if (ayam.Berat <= 0)
            {
                pesan = "Berat ayam harus lebih dari 0.";
                return false;
            }

            int result = _repo.Update(ayam);
            pesan = result > 0 ? "Data ayam berhasil diperbarui." : "Data ayam tidak ditemukan.";
            return result > 0;
        }

        // DELETE - Hapus data ayam berdasarkan ID
        public bool Delete(string idAyam, out string pesan)
        {
            if (string.IsNullOrWhiteSpace(idAyam))
            {
                pesan = "Pilih data ayam yang ingin dihapus.";
                return false;
            }

            int result = _repo.Delete(idAyam);
            pesan = result > 0 ? "Data ayam berhasil dihapus." : "Gagal menghapus data ayam.";
            return result > 0;
        }

        // STATISTIK - Jumlah total ayam
        public int GetTotalAyam()
        {
            return _repo.GetTotalAyam();
        }

        // STATISTIK - Jumlah ayam sakit
        public int GetTotalAyamSakit()
        {
            return _repo.GetTotalAyamSakit();
        }
    }
}
