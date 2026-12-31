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
        #region Helper - Mapping DataReader ke Entity RiwayatAkses
        private RiwayatAkses MapReaderToAkses(SQLiteDataReader reader)
        {
            return new RiwayatAkses
            {
                ID_Riwayat = reader.GetInt32(0),
                Waktu_akses = reader.GetString(1),
                ID_Pegawai = reader.GetString(2),
                // Jika pegawai sudah dihapus, tampilkan "-"
                Nama_Pegawai = reader.IsDBNull(3) ? "-" : reader.GetString(3)
            };
        }
        #endregion

        #region Create - Catat Riwayat Akses Baru
        public int Create(RiwayatAkses akses)
        {
            string sql = @"INSERT INTO Riwayat_Akses (Waktu_akses, ID_Pegawai)
                           VALUES (@Waktu_akses, @ID_Pegawai);";

            using (SQLiteConnection conn = DbConnetion.GetOpenConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Waktu_akses", akses.Waktu_akses);
                cmd.Parameters.AddWithValue("@ID_Pegawai", akses.ID_Pegawai);

                return cmd.ExecuteNonQuery();
            }
        }
        #endregion

        #region Read - Ambil Riwayat Akses (JOIN Pegawai)
        public List<RiwayatAkses> ReadAll()
        {
            var list = new List<RiwayatAkses>();
            string sql = @"SELECT r.ID_Riwayat, r.Waktu_akses, r.ID_Pegawai, p.Nama
                           FROM Riwayat_Akses r
                           LEFT JOIN Pegawai p ON r.ID_Pegawai = p.ID_Pegawai
                           ORDER BY r.ID_Riwayat ASC;";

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
            string sql = @"SELECT r.ID_Riwayat, r.Waktu_akses, r.ID_Pegawai, p.Nama
                           FROM Riwayat_Akses r
                           LEFT JOIN Pegawai p ON r.ID_Pegawai = p.ID_Pegawai
                           ORDER BY r.Waktu_akses DESC;";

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
        #endregion
    }
}
