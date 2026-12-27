using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ternak_Ayam.Models.Entity;
using Ternak_Ayam.Models.Repository;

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
            return _repo.ReadAll();
        }
    }
}
