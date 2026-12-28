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

        // 
        public List<RiwayatAkses> ReadAll()
        {
            return _repo_riwayatakses.ReadAll();

        }
    }
}

