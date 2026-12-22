using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Ternak_Ayam.Models.Entity
{

        public class Pegawai
        {
            public string ID_Pegawai { get; set; } = string.Empty;
            public string Nama { get; set; } = string.Empty;
            public string Jabatan { get; set; } = string.Empty; // 'Admin' | 'Pegawai'
            public string NO_HP { get; set; }
            public string Password { get; set; } = string.Empty;

            public List<RiwayatAkses> RiwayatAksesList { get; set; } = new List<RiwayatAkses>();

        }
 }