using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ternak_Ayam.Models.Entity
{
    public class RiwayatAkses
    {
        public int ID_Riwayat { get; set; }
        public string Waktu_akses { get; set; } = string.Empty;
        public string ID_Pegawai { get; set; } = string.Empty;

        private Pegawai Pegawai { get; set; }

        public string Nama_Pegawai { get; set; }
    }

}
