using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ternak_Ayam.Config;
using Ternak_Ayam.Models.Entity;

namespace Ternak_Ayam.Models.Repository
{
    internal class KandangRepository
    {
        // READ ALL - Ambil semua data Kandang
        public List<Kandang> ReadAll()
        {
            var list = new List<Kandang>();
            string sql = "SELECT ID_Kandang, Status_Kandang FROM Kandang ORDER BY ID_Kandang ASC;";

            using (SQLiteConnection conn = DbConnetion.GetOpenConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            using (SQLiteDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    list.Add(MapReaderToKandang(reader));
                }
            }

            return list;
        }
        //Jumlah Kandang
        public int GetTotalKandang()
        {
            string sql = "SELECT COUNT(*) FROM Kandang;";

            using (SQLiteConnection conn = DbConnetion.GetOpenConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // Helper mapping reader -> object Pegawai
        private Kandang MapReaderToKandang(SQLiteDataReader reader)
        {
            return new Kandang
            {
                // Helper mapping reader -> object kandang
                ID_Kandang = reader.GetString(0),           
                Status_Kandang = reader.GetString(1)        
               
            };
        }
    }
}
