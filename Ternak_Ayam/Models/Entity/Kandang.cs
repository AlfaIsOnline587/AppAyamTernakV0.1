using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ternak_Ayam.Models.Entity
{
    public class Kandang
    {
        public string ID_Kandang { get; set; } = string.Empty;
        public string Status_Kandang { get; set; } = string.Empty; // 'Aktif' | 'Kosong' | 'Perbaikan'

        public List<Ayam> AyamList { get; set; } = new List<Ayam>();
    }
}
