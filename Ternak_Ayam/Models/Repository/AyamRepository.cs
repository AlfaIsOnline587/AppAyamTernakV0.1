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
    internal class AyamRepository
    {

        // READ ALL - Ambil semua data Ayam
        public List<Ayam> ReadAll()
        {
            var list = new List<Ayam>();
            string sql = "SELECT ID_Ayam, ID_Kandang, Jenis, Status_kesehatan, Berat, Jenis_Kelamin FROM Ayam ORDER BY ID_Ayam ASC;";

            using (SQLiteConnection conn = DbConnetion.GetOpenConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            using (SQLiteDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    list.Add(MapReaderToAyam(reader));
                }
            }

            return list;
        }

        // Helper mapping reader -> object Pegawai
        private Ayam MapReaderToAyam(SQLiteDataReader reader)
        {
            return new Ayam
            {
                // Helper mapping reader -> object Ayam
                ID_Ayam = reader.GetString(0),           // Kolom ke-0: ID_Ayam
                ID_Kandang = reader.GetString(1),        // Kolom ke-1: ID_Kandang
                Jenis = reader.GetString(2),             // Kolom ke-2: Jenis
                Status_kesehatan = reader.GetString(3),  // Kolom ke-3: Status_kesehatan
                Berat = reader.GetDouble(4),             // Kolom ke-4: Berat (angka desimal)
                Jenis_Kelamin = reader.GetString(5)      // Kolom ke-5: Jenis_Kelamin
            };
        }
    }
}
