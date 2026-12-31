using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ternak_Ayam.Models.Entity;
using Ternak_Ayam.Models.Repository;


namespace Ternak_Ayam.Controller
{
    public class AuthController
    {
        private readonly PegawaiRepository _repo_pegawai;
        private readonly RiwayatAksesRepository _repo_riwayatakses;

        public AuthController()
        {
            _repo_pegawai = new PegawaiRepository();
            _repo_riwayatakses = new RiwayatAksesRepository();
        }

        // LOGIN - Dipakai di FrmLogin
        public Pegawai Login(string nama, string password, out string message)
        {
            if (string.IsNullOrWhiteSpace(nama) || string.IsNullOrWhiteSpace(password))
            {
                message = "Nama dan Password wajib diisi.";
                return null;
            }

            try
            {
                Pegawai user = _repo_pegawai.Login(nama.Trim(), password);
                if (user == null)
                {
                    message = "Nama atau Password salah.";
                    return null;
                }

                message = "Login berhasil.";
                return user;
            }
            catch (Exception ex)
            {
                message = "Gagal melakukan login: " + ex.Message;
                return null;
            }
        }

        
        #region Create - Catat Log Akses Pegawai
        public int CatatAkses(string idPegawai)
        {
            if (string.IsNullOrWhiteSpace(idPegawai))
                throw new ArgumentException("ID Pegawai tidak valid untuk dicatat.");

            var akses = new RiwayatAkses
            {
                ID_Pegawai = idPegawai,
                // Format standar ISO (yyyy-MM-dd HH:mm:ss) agar urutan ORDER BY Waktu_akses DESC akurat
                Waktu_akses = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };

            return _repo_riwayatakses.Create(akses);
        }
        #endregion

        #region Read - Ambil Data Riwayat Akses
        public List<RiwayatAkses> ReadAll()
        {
            return _repo_riwayatakses.ReadAll();
        }

        public List<RiwayatAkses> GetToAksesNew()
        {
            return _repo_riwayatakses.GetToAksesNew();
        }
        #endregion
    }
}


