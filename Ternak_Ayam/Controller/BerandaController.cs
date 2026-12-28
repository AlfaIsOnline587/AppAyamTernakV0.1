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

        public BerandaController()
        {
            _repo_ayam = new AyamRepository();
            _repo_Pegawai = new PegawaiRepository();
        }

        public int GetTotalPegawai()
        {
            return _repo_Pegawai.GetTotalPegawai();
        }
    }
}
