using System;
using System.Collections.Generic;
using Ternak_Ayam.Models.Entity;
using Ternak_Ayam.Models.Repository;

namespace Ternak_Ayam.Controller
{
    public class KandangController
    {
        //Connet To Repo Kandang
        #region Repository - kandang
        private readonly KandangRepository _repo;

        public KandangController()
        {
            _repo = new KandangRepository();
        }
        #endregion

        //Cont Create Kandang
        #region Create - Tambah Data Kandang
        public int Create(Kandang kandang)
        {
            if (string.IsNullOrWhiteSpace(kandang.ID_Kandang))
                throw new ArgumentException("ID Kandang tidak boleh kosong.");

            if (string.IsNullOrWhiteSpace(kandang.Status_Kandang))
                throw new ArgumentException("Status Kandang harus dipilih.");

            return _repo.Create(kandang);
        }
        #endregion

        //Cont Read Kandang
        #region Read - Ambil & Cari Data Kandang
        public List<Kandang> GetAll()
        {
            return _repo.GetKandang("", "");
        }

        public List<Kandang> SearchKandang(string idkandang, string statuskandang)
        {
            return _repo.GetKandang(idkandang, statuskandang);
        }
        #endregion

        //Cont Update Kandang
        #region Update - Ubah Data Kandang
        public int Update(Kandang kandang)
        {
            if (string.IsNullOrWhiteSpace(kandang.ID_Kandang))
                throw new ArgumentException("ID Kandang tidak boleh kosong.");

            if (string.IsNullOrWhiteSpace(kandang.Status_Kandang))
                throw new ArgumentException("Status Kandang harus dipilih.");

            return _repo.Update(kandang);
        }
        #endregion

        //Cont Delete Kandang
        #region Delete - Hapus Data Kandang
        public int Delete(string idKandang)
        {
            if (string.IsNullOrWhiteSpace(idKandang))
                throw new ArgumentException("Pilih data kandang yang akan dihapus.");

            return _repo.Delete(idKandang);
        }
        #endregion

        //Cont Summary Kandang
        #region Aggregate - Hitung Total Kandang
        public int GetTotalKandang()
        {
            return _repo.GetTotalKandang();
        }
        #endregion
    }
}