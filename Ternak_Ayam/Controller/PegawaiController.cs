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

        #region Auth - Login Pegawai
        public Pegawai Login(string nama, string password)
        {
            if (string.IsNullOrWhiteSpace(nama))
                throw new ArgumentException("Nama tidak boleh kosong.");

            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password tidak boleh kosong.");

            return _repo.Login(nama, password);
        }
        #endregion

        #region Create - Tambah Data Pegawai
        public int Create(Pegawai pegawai)
        {
            ValidasiPegawai(pegawai);

            // Cek apakah ID_Pegawai sudah terdaftar agar tidak error duplicate key SQLite
            if (_repo.ReadById(pegawai.ID_Pegawai) != null)
                throw new ArgumentException($"ID Pegawai '{pegawai.ID_Pegawai}' sudah digunakan.");

            return _repo.Create(pegawai);
        }
        #endregion

        #region Read - Ambil & Cari Data Pegawai
        public List<Pegawai> ReadAll()
        {
            return _repo.ReadAll();
        }

        public Pegawai ReadById(string idPegawai)
        {
            if (string.IsNullOrWhiteSpace(idPegawai))
                return null;

            return _repo.ReadById(idPegawai);
        }

        public List<Pegawai> ReadByNama(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return _repo.ReadAll();

            return _repo.ReadByNama(keyword);
        }
        #endregion

        #region Update - Ubah Data Pegawai
        public int Update(Pegawai pegawai)
        {
            ValidasiPegawai(pegawai);
            return _repo.Update(pegawai);
        }
        #endregion

        #region Delete - Hapus Data Pegawai
        public int Delete(string idPegawai)
        {
            if (string.IsNullOrWhiteSpace(idPegawai))
                throw new ArgumentException("Pilih data pegawai yang akan dihapus.");

            return _repo.Delete(idPegawai);
        }
        #endregion

        #region Aggregate - Hitung Total Pegawai
        public int GetTotalPegawai()
        {
            return _repo.GetTotalPegawai();
        }
        #endregion

        #region Helper - Validasi Input Pegawai
        private void ValidasiPegawai(Pegawai pegawai)
        {
            if (pegawai == null)
                throw new ArgumentNullException(nameof(pegawai));

            if (string.IsNullOrWhiteSpace(pegawai.ID_Pegawai))
                throw new ArgumentException("ID Pegawai tidak boleh kosong.");

            if (string.IsNullOrWhiteSpace(pegawai.Nama))
                throw new ArgumentException("Nama pegawai tidak boleh kosong.");

            if (string.IsNullOrWhiteSpace(pegawai.Jabatan))
                throw new ArgumentException("Jabatan harus dipilih atau diisi.");

            if (string.IsNullOrWhiteSpace(pegawai.Password))
                throw new ArgumentException("Password tidak boleh kosong.");
        }
        #endregion


    }
}

