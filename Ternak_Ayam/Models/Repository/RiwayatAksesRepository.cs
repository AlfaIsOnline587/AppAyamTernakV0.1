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
    internal class RiwayatAksesRepository
    {
        // READ ALL - Ambil semua data Akses
        public List<RiwayatAkses> ReadAll()
        {
            var list = new List<RiwayatAkses>();
            string sql = "SELECT ID_Riwayat, Waktu_akses, ID_Pegawai FROM Riwayat_Akses ORDER BY ID_Riwayat ASC;";

            using (SQLiteConnection conn = DbConnetion.GetOpenConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            using (SQLiteDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    list.Add(MapReaderToAkses(reader));
                }
            }

            return list;
        }

        public List<RiwayatAkses> GetToAksesNew()
        {
            var list = new List<RiwayatAkses>();
            string sql = "SELECT * FROM Riwayat_Akses ORDER BY Waktu_akses DESC;";

            using (SQLiteConnection conn = DbConnetion.GetOpenConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            using (SQLiteDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    list.Add(MapReaderToAkses(reader));
                }
            }

            return list;
        }

        // Helper mapping reader -> object Pegawai
        private RiwayatAkses MapReaderToAkses(SQLiteDataReader reader)
        {
            return new RiwayatAkses
            {
                // Helper mapping reader -> object kandang
                ID_Riwayat = reader.GetInt32(0),     
                Waktu_akses = reader.GetString(1),   
                ID_Pegawai = reader.GetString(2)     
            };
        }
    }
}
