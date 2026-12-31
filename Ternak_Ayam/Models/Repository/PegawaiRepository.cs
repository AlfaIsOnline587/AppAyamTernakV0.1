using System;
using System.Collections.Generic;
using System.Data.SQLite;
using Ternak_Ayam.Config;
using Ternak_Ayam.Models.Entity;

namespace Ternak_Ayam.Models.Repository
{
    public class PegawaiRepository
    {

        #region Helper - Mapping DataReader ke Entity Pegawai
        private Pegawai MapReaderToPegawai(SQLiteDataReader reader)
        {
            return new Pegawai
            {
                ID_Pegawai = reader.GetString(0),
                Nama = reader.GetString(1),
                Jabatan = reader.GetString(2),
                NO_HP = reader.IsDBNull(3) ? null : reader.GetString(3),
                Password = reader.GetString(4)
            };
        }
        #endregion

        #region Auth - Login Pegawai
        public Pegawai Login(string nama, string password)
        {
            string sql = @"SELECT ID_Pegawai, Nama, Jabatan, NO_HP, Password 
                       FROM Pegawai 
                       WHERE Nama = @Nama AND Password = @Password;";

            using (SQLiteConnection conn = DbConnetion.GetOpenConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Nama", nama);
                cmd.Parameters.AddWithValue("@Password", password);

                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapReaderToPegawai(reader);
                    }
                }
            }

            return null;
        }
        #endregion

        #region Create - Tambah Data Pegawai
        public int Create(Pegawai p)
        {
            string sql = @"INSERT INTO Pegawai (ID_Pegawai, Nama, Jabatan, NO_HP, Password)
                       VALUES (@ID_Pegawai, @Nama, @Jabatan, @NO_HP, @Password);";

            using (SQLiteConnection conn = DbConnetion.GetOpenConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ID_Pegawai", p.ID_Pegawai);
                cmd.Parameters.AddWithValue("@Nama", p.Nama);
                cmd.Parameters.AddWithValue("@Jabatan", p.Jabatan);
                cmd.Parameters.AddWithValue("@NO_HP", (object)p.NO_HP ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Password", p.Password);

                return cmd.ExecuteNonQuery();
            }
        }
        #endregion

        #region Read - Ambil & Cari Data Pegawai
        public List<Pegawai> ReadAll()
        {
            var list = new List<Pegawai>();
            string sql = "SELECT ID_Pegawai, Nama, Jabatan, NO_HP, Password FROM Pegawai ORDER BY ID_Pegawai ASC;";

            using (SQLiteConnection conn = DbConnetion.GetOpenConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            using (SQLiteDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    list.Add(MapReaderToPegawai(reader));
                }
            }

            return list;
        }

        public Pegawai ReadById(string idPegawai)
        {
            string sql = "SELECT ID_Pegawai, Nama, Jabatan, NO_HP, Password FROM Pegawai WHERE ID_Pegawai = @ID_Pegawai;";

            using (SQLiteConnection conn = DbConnetion.GetOpenConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ID_Pegawai", idPegawai);

                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapReaderToPegawai(reader);
                    }
                }
            }

            return null;
        }

        public List<Pegawai> ReadByNama(string keyword)
        {
            var list = new List<Pegawai>();
            string sql = @"SELECT ID_Pegawai, Nama, Jabatan, NO_HP, Password 
                       FROM Pegawai 
                       WHERE Nama LIKE @Keyword OR ID_Pegawai LIKE @Keyword
                       ORDER BY ID_Pegawai ASC;";

            using (SQLiteConnection conn = DbConnetion.GetOpenConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");

                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(MapReaderToPegawai(reader));
                    }
                }
            }

            return list;
        }
        #endregion

        #region Update - Ubah Data Pegawai
        public int Update(Pegawai p)
        {
            string sql = @"UPDATE Pegawai 
                       SET Nama = @Nama, 
                           Jabatan = @Jabatan, 
                           NO_HP = @NO_HP, 
                           Password = @Password
                       WHERE ID_Pegawai = @ID_Pegawai;";

            using (SQLiteConnection conn = DbConnetion.GetOpenConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ID_Pegawai", p.ID_Pegawai);
                cmd.Parameters.AddWithValue("@Nama", p.Nama);
                cmd.Parameters.AddWithValue("@Jabatan", p.Jabatan);
                cmd.Parameters.AddWithValue("@NO_HP", (object)p.NO_HP ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Password", p.Password);

                return cmd.ExecuteNonQuery();
            }
        }
        #endregion

        #region Delete - Hapus Data Pegawai
        public int Delete(string idPegawai)
        {
            string sql = "DELETE FROM Pegawai WHERE ID_Pegawai = @ID_Pegawai;";

            using (SQLiteConnection conn = DbConnetion.GetOpenConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ID_Pegawai", idPegawai);
                return cmd.ExecuteNonQuery();
            }
        }
        #endregion

        #region Aggregate - Hitung Total Pegawai
        public int GetTotalPegawai()
        {
            string sql = "SELECT COUNT(*) FROM Pegawai;";

            using (SQLiteConnection conn = DbConnetion.GetOpenConnection())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
        #endregion
    }

}