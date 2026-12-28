using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ternak_Ayam.Models.Entity;
using Ternak_Ayam.Models.Repository;

namespace Ternak_Ayam.Controller
{
    public class KandangController
    {
        private readonly KandangRepository _repo;

        public KandangController()
        {
            _repo = new KandangRepository();
        }

        // READ ALL - Ambil semua data ayam
        public List<Kandang> ReadAll()
        {
            return _repo.ReadAll();
        }
    }
}
