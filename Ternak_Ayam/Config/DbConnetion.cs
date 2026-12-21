using System;
using System.Data.SQLite;
using System.IO;

namespace Ternak_Ayam.Config
{
    public class DbConnetion
    {
        private static readonly object _initLock = new object();
        private static bool _isInitialized = false;

        /// <summary>
        /// Path absolut ke file database lokal SQLite (Database\DbTernakAyam.db).
        /// </summary>
        public static string DatabasePath
        {
            get
            {
                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database", "DbTernakAyam.db");
            }
        }

        /// <summary>
        /// Path absolut ke file skema SQL (Database\schema.sql).
        /// </summary>
        public static string SchemaPath
        {
            get
            {
                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database", "schema.sql");
            }
        }

        /// <summary>
        /// Connection string SQLite dengan Foreign Keys aktif.
        /// </summary>
        public static string ConnectionString
        {
            get
            {
                return string.Format("Data Source={0};Version=3;Foreign Keys=True;", DatabasePath);
            }
        }

        /// <summary>
        /// Membuat instance koneksi SQLite baru (belum dibuka).
        /// Gunakan dengan blok using: using (var conn = DbConnetion.GetConnection()) { conn.Open(); ... }
        /// </summary>
        public static SQLiteConnection GetConnection()
        {
            EnsureDatabaseInitialized();
            return new SQLiteConnection(ConnectionString);
        }

        /// <summary>
        /// Membuat dan langsung membuka koneksi SQLite baru.
        /// </summary>
        public static SQLiteConnection GetOpenConnection()
        {
            SQLiteConnection conn = GetConnection();
            conn.Open();
            return conn;
        }

        /// <summary>
        /// Memastikan folder Database, file DbTernakAyam.db, dan seluruh tabel sudah tersedia.
        /// </summary>
        public static void InitializeDatabase()
        {
            lock (_initLock)
            {
                string dbDir = Path.GetDirectoryName(DatabasePath);
                if (!string.IsNullOrEmpty(dbDir) && !Directory.Exists(dbDir))
                {
                    Directory.CreateDirectory(dbDir);
                }

                bool isNewFile = !File.Exists(DatabasePath);
                if (isNewFile)
                {
                    SQLiteConnection.CreateFile(DatabasePath);
                }

                using (SQLiteConnection conn = new SQLiteConnection(ConnectionString))
                {
                    conn.Open();
                    using (SQLiteCommand cmd = conn.CreateCommand())
                    {
                        if (isNewFile && File.Exists(SchemaPath))
                        {
                            cmd.CommandText = File.ReadAllText(SchemaPath);
                            cmd.ExecuteNonQuery();
                        }
                        else if (isNewFile)
                        {
                            cmd.CommandText = DefaultSchemaSql;
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                _isInitialized = true;
            }
        }

        /// <summary>
        /// Menguji apakah koneksi ke database lokal berhasil.
        /// </summary>
        public static bool TestConnection(out string errorMessage)
        {
            try
            {
                using (SQLiteConnection conn = GetOpenConnection())
                using (SQLiteCommand cmd = new SQLiteCommand("SELECT 1;", conn))
                {
                    cmd.ExecuteScalar();
                }

                errorMessage = string.Empty;
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Reset status inisialisasi (berguna setelah proses restore database).
        /// </summary>
        public static void ResetPool()
        {
            lock (_initLock)
            {
                SQLiteConnection.ClearAllPools();
                _isInitialized = false;
            }
        }

        private static void EnsureDatabaseInitialized()
        {
            if (!_isInitialized || !File.Exists(DatabasePath))
            {
                InitializeDatabase();
            }
        }

        private const string DefaultSchemaSql = @"
PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS Pegawai (
    ID_Pegawai TEXT PRIMARY KEY,
    Nama       TEXT NOT NULL,
    Jabatan    TEXT NOT NULL CHECK (Jabatan IN ('Admin', 'Pegawai')),
    NO_HP      TEXT,
    Password   TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS Kandang (
    ID_Kandang     TEXT PRIMARY KEY,
    Status_Kandang TEXT NOT NULL CHECK (Status_Kandang IN ('Aktif', 'Kosong', 'Perbaikan'))
);

CREATE TABLE IF NOT EXISTS Ayam (
    ID_Ayam          TEXT PRIMARY KEY,
    ID_Kandang       TEXT NOT NULL,
    Jenis            TEXT NOT NULL CHECK (Jenis IN ('Broiler', 'Kampung', 'Petelur', 'Pejantan')),
    Status_kesehatan TEXT NOT NULL CHECK (Status_kesehatan IN ('Sehat', 'Sakit', 'Karantina')),
    Berat            REAL NOT NULL CHECK (Berat >= 0),
    Jenis_Kelamin    TEXT NOT NULL CHECK (Jenis_Kelamin IN ('jantan', 'betina')),
    FOREIGN KEY (ID_Kandang) REFERENCES Kandang(ID_Kandang)
        ON UPDATE CASCADE
        ON DELETE RESTRICT
);

CREATE TABLE IF NOT EXISTS Riwayat_Akses (
    ID_Riwayat  INTEGER PRIMARY KEY AUTOINCREMENT,
    Waktu_akses TEXT NOT NULL DEFAULT (datetime('now', 'localtime')),
    ID_Pegawai  TEXT NOT NULL,
    FOREIGN KEY (ID_Pegawai) REFERENCES Pegawai(ID_Pegawai)
        ON UPDATE CASCADE
        ON DELETE CASCADE
);

INSERT OR IGNORE INTO Pegawai (ID_Pegawai, Nama, Jabatan, NO_HP, Password) VALUES
    ('PGW001', 'Admin', 'Admin', '081234567890', 'admin123');
";
    }
}
