using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ternak_Ayam.Config;
using Ternak_Ayam.Models.Entity;
using Ayam = Ternak_Ayam.Models.Entity.Ayam;

namespace Ternak_Ayam.Models.Repository
{
    internal class AyamRepository
    {

        // Helper mapping dari SQLiteDataReader ke objek Ayam
        private Ayam MapReaderToAyam(SQLiteDataReader reader)
        {
            return new Ayam
            {
                ID_Ayam = reader["ID_Ayam"].ToString(),
                ID_Kandang = reader["ID_Kandang"].ToString(),
                Jenis = reader["Jenis"].ToString(),
                Status_kesehatan = reader["Status_kesehatan"].ToString(),
                Berat = Convert.ToDouble(reader["Berat"]),
                Jenis_Kelamin = reader["Jenis_Kelamin"].ToString()
            };
        }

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

        // SEARCH / FILTER - Sesuai control pencarian di FrmDataAyam
        public List<Ayam> Search(string idAyam, string jenis, string kelamin)
        {
            var list = new List<Ayam>();
            string sql = "SELECT ID_Ayam, ID_Kandang, Jenis, Status_kesehatan, Berat, Jenis_Kelamin FROM Ayam WHERE 1=1";

            if (!string.IsNullOrWhiteSpace(idAyam))
                sql += " AND ID_Ayam LIKE @idAyam";
            if (!string.IsNullOrWhiteSpace(jenis) && jenis != "Semua")
                sql += " AND Jenis = @jenis";
            if (!string.IsNullOrWhiteSpace(kelamin) && kelamin != "Semua")
                sql += " AND Jenis_Kelamin = @kelamin";

            sql += " ORDER BY ID_Ayam ASC;";

            using (SQLiteConnection conn = DbConnetion.GetOpenConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                if (!string.IsNullOrWhiteSpace(idAyam))
                    cmd.Parameters.AddWithValue("@idAyam", "%" + idAyam + "%");
                if (!string.IsNullOrWhiteSpace(jenis) && jenis != "Semua")
                    cmd.Parameters.AddWithValue("@jenis", jenis);
                if (!string.IsNullOrWhiteSpace(kelamin) && kelamin != "Semua")
                    cmd.Parameters.AddWithValue("@kelamin", kelamin);

                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(MapReaderToAyam(reader));
                    }
                }
            }

            return list;
        }

        // CREATE - Tambah data Ayam
        public int Create(Ayam ayam)
        {
            string sql = @"INSERT INTO Ayam (ID_Ayam, ID_Kandang, Jenis, Status_kesehatan, Berat, Jenis_Kelamin)
                           VALUES (@idAyam, @idKandang, @jenis, @status, @berat, @kelamin);";

            using (SQLiteConnection conn = DbConnetion.GetOpenConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@idAyam", ayam.ID_Ayam);
                cmd.Parameters.AddWithValue("@idKandang", ayam.ID_Kandang);
                cmd.Parameters.AddWithValue("@jenis", ayam.Jenis);
                cmd.Parameters.AddWithValue("@status", ayam.Status_kesehatan);
                cmd.Parameters.AddWithValue("@berat", ayam.Berat);
                cmd.Parameters.AddWithValue("@kelamin", ayam.Jenis_Kelamin);

                return cmd.ExecuteNonQuery();
            }
        }

        // UPDATE - Ubah data Ayam
        public int Update(Ayam ayam)
        {
            string sql = @"UPDATE Ayam
                           SET ID_Kandang = @idKandang,
                               Jenis = @jenis,
                               Status_kesehatan = @status,
                               Berat = @berat,
                               Jenis_Kelamin = @kelamin
                           WHERE ID_Ayam = @idAyam;";

            using (SQLiteConnection conn = DbConnetion.GetOpenConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@idAyam", ayam.ID_Ayam);
                cmd.Parameters.AddWithValue("@idKandang", ayam.ID_Kandang);
                cmd.Parameters.AddWithValue("@jenis", ayam.Jenis);
                cmd.Parameters.AddWithValue("@status", ayam.Status_kesehatan);
                cmd.Parameters.AddWithValue("@berat", ayam.Berat);
                cmd.Parameters.AddWithValue("@kelamin", ayam.Jenis_Kelamin);

                return cmd.ExecuteNonQuery();
            }
        }

        // DELETE - Hapus data Ayam
        public int Delete(string idAyam)
        {
            string sql = "DELETE FROM Ayam WHERE ID_Ayam = @idAyam;";

            using (SQLiteConnection conn = DbConnetion.GetOpenConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@idAyam", idAyam);
                return cmd.ExecuteNonQuery();
            }
        }

        // Jumlah Ayam
        public int GetTotalAyam()
        {
            string sql = "SELECT COUNT(*) FROM Ayam;";

            using (SQLiteConnection conn = DbConnetion.GetOpenConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // Jumlah Ayam Sakit
        public int GetTotalAyamSakit()
        {
            string sql = "SELECT COUNT(*) FROM Ayam WHERE Status_kesehatan = 'Sakit';";

            using (SQLiteConnection conn = DbConnetion.GetOpenConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
    }
}
