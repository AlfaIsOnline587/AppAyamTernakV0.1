PRAGMA foreign_keys = ON;

-- =============================================
-- Skema Database Lokal SQLite - AppTernakAyam
-- =============================================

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

-- Index untuk mempercepat pencarian & filter
CREATE INDEX IF NOT EXISTS idx_ayam_kandang ON Ayam(ID_Kandang);
CREATE INDEX IF NOT EXISTS idx_ayam_jenis ON Ayam(Jenis);
CREATE INDEX IF NOT EXISTS idx_ayam_kelamin ON Ayam(Jenis_Kelamin);
CREATE INDEX IF NOT EXISTS idx_riwayat_pegawai ON Riwayat_Akses(ID_Pegawai);
CREATE INDEX IF NOT EXISTS idx_riwayat_waktu ON Riwayat_Akses(Waktu_akses);

-- =============================================
-- Data Awal (Seed Data)
-- =============================================

INSERT OR IGNORE INTO Pegawai (ID_Pegawai, Nama, Jabatan, NO_HP, Password) VALUES
    ('PGW001', 'Admin', 'Admin', '081234567890', 'admin123'),
    ('PGW002', 'Budi Santoso', 'Pegawai', '081298765432', 'pegawai123'),
    ('PGW003', 'Siti Aminah', 'Pegawai', '085612345678', 'pegawai123');

INSERT OR IGNORE INTO Kandang (ID_Kandang, Status_Kandang) VALUES
    ('KDG001', 'Aktif'),
    ('KDG002', 'Aktif'),
    ('KDG003', 'Kosong'),
    ('KDG004', 'Perbaikan');

INSERT OR IGNORE INTO Ayam (ID_Ayam, ID_Kandang, Jenis, Status_kesehatan, Berat, Jenis_Kelamin) VALUES
    ('AYM001', 'KDG001', 'Broiler',  'Sehat',     2.4, 'jantan'),
    ('AYM002', 'KDG001', 'Broiler',  'Sehat',     2.1, 'betina'),
    ('AYM003', 'KDG002', 'Petelur',  'Sehat',     1.8, 'betina'),
    ('AYM004', 'KDG002', 'Kampung',  'Sakit',     1.5, 'jantan'),
    ('AYM005', 'KDG001', 'Pejantan', 'Karantina', 2.7, 'jantan');

INSERT OR IGNORE INTO Riwayat_Akses (ID_Riwayat, Waktu_akses, ID_Pegawai) VALUES
    (1, '2026-12-21 08:00:00', 'PGW001'),
    (2, '2026-12-21 09:15:00', 'PGW002');
