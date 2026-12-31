using System;
using System.Collections.Generic;
using System.Data.SQLite;
using Ternak_Ayam.Config;
using Ternak_Ayam.Models.Entity;

namespace Ternak_Ayam.Models.Repository
{
    internal class KandangRepository
    {

        //Repo Helper Kandang
        #region Helper - Mapping DataReader ke Entity Kandang
        private Kandang MapReaderToKandang(SQLiteDataReader reader)
        {

            return new Kandang
            {
                // Helper mapping reader -> object kandang
                ID_Kandang = reader["ID_Kandang"].ToString(),
                Status_Kandang = reader["Status_Kandang"].ToString()

            };

        }
        #endregion

        //Repo Create Kandang
        #region Create - Tambah Data Kandang
        public int Create(Kandang kandang)
        {

            string sql = @"INSERT INTO Kandang (ID_Kandang, Status_Kandang)
                           VALUES (@idKandang, @status);";

            using (SQLiteConnection conn = DbConnetion.GetOpenConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {

                cmd.Parameters.AddWithValue("@idKandang", kandang.ID_Kandang);
                cmd.Parameters.AddWithValue("@status", kandang.Status_Kandang);


                return cmd.ExecuteNonQuery();
            }

        }
        #endregion

        //Repo READ Kandang
        #region Read - Cari & Filter Kandang (FrmDataKandang)
        public List<Kandang> GetKandang(string idkandang, string statuskandang)
        {

            var list = new List<Kandang>();
            string sql = "SELECT ID_Kandang, Status_Kandang FROM Kandang WHERE 1=1";

            if (!string.IsNullOrWhiteSpace(idkandang))
                sql += " AND ID_Kandang LIKE @idkandang";
            if (!string.IsNullOrWhiteSpace(statuskandang) && statuskandang != "Semua")
                sql += " AND Status_Kandang = @statuskandang";


            sql += " ORDER BY ID_Kandang ASC;";

            using (SQLiteConnection conn = DbConnetion.GetOpenConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                if (!string.IsNullOrWhiteSpace(idkandang))
                    cmd.Parameters.AddWithValue("@idkandang", "%" + idkandang + "%");
                if (!string.IsNullOrWhiteSpace(statuskandang) && statuskandang != "Semua")
                    cmd.Parameters.AddWithValue("@statuskandang", statuskandang);


                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(MapReaderToKandang(reader));
                    }
                }
            }

            return list;

        }
        #endregion

        //Repo Update Kandang
        #region Update - Ubah Data Kandang
        public int Update(Kandang kandang)
        {
            string sql = @"UPDATE Kandang 
                           SET Status_Kandang = @status 
                           WHERE ID_Kandang = @idKandang;";

            using (SQLiteConnection conn = DbConnetion.GetOpenConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@idKandang", kandang.ID_Kandang);
                cmd.Parameters.AddWithValue("@status", kandang.Status_Kandang);

                return cmd.ExecuteNonQuery();
            }
        }
        #endregion

        //Repo Delete Kandang
        #region  DELETE - Hapus data Kandang
        public int Delete(string idKandang)
        {
            string sql = "DELETE FROM Kandang WHERE ID_Kandang = @idKandang;";

            using (SQLiteConnection conn = DbConnetion.GetOpenConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@idKandang", idKandang);

                return cmd.ExecuteNonQuery();
            }
        }
        #endregion

        //Repo Summary Kandang
        #region Aggregate - Hitung Total Kandang
        public int GetTotalKandang()
        {

            string sql = "SELECT COUNT(*) FROM Kandang;";

            using (SQLiteConnection conn = DbConnetion.GetOpenConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                return Convert.ToInt32(cmd.ExecuteScalar());
            }

        }
        #endregion
    }
}
