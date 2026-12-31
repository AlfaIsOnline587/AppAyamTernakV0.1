using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ternak_Ayam.Models.Entity
{
    public class Ayam
    {
        public string ID_Ayam { get; set; } = string.Empty;
        public string ID_Kandang { get; set; } = string.Empty;
        public string Jenis { get; set; } = string.Empty; // 'Broiler' | 'Kampung' | 'Petelur' | 'Pejantan'
        public string Status_kesehatan { get; set; } = string.Empty; // 'Sehat' | 'Sakit' | 'Karantina'
        public double Berat { get; set; }
        public string Jenis_Kelamin { get; set; } = string.Empty; // 'jantan' | 'betina'

         private Kandang Kandang { get; set; }
    }
}
