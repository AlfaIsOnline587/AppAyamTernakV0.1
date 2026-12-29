using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ternak_Ayam.Models.Entity;
using Ternak_Ayam.Models.Repository;

namespace Ternak_Ayam.Controller
{
    internal class BerandaController
    {
        private readonly AyamRepository _repo_ayam;
        private readonly KandangRepository _repo_kandang;
        private readonly PegawaiRepository _repo_Pegawai;
        private readonly RiwayatAksesRepository _repo_RiwayatAkses;

        public BerandaController()
        {
            _repo_ayam = new AyamRepository();
            _repo_Pegawai = new PegawaiRepository();
            _repo_kandang = new KandangRepository();
            _repo_RiwayatAkses = new RiwayatAksesRepository();
        }

        public int GetTotalPegawai()
        {
            return _repo_Pegawai.GetTotalPegawai();
        }

        public int GetTotalAyam()
        {
            return _repo_ayam.GetTotalAyam();
        }

        public int GetTotalKandang()
        {
            return _repo_kandang.GetTotalKandang(); 
        }

        public int GetTotalAyamSakit()
        {
            return _repo_ayam.GetTotalAyamSakit();
        }

        public List<RiwayatAkses> GetToAksesNew()
        {
            return _repo_RiwayatAkses.GetToAksesNew();

        }
    }
}
