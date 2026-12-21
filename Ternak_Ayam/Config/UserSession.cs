using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ternak_Ayam.Models.Entity;

namespace Ternak_Ayam.Config
{
    internal class UserSession
    {

        public static Pegawai CurrentUser { get; private set; }

        // Cek apakah sudah ada user yang login
        public static bool IsLoggedIn
        {
            get { return CurrentUser != null; }
        }

        public static void SetUser(Pegawai user)
        {
            CurrentUser = user;
        }

        public static void Clear()
        {
            CurrentUser = null;
        }
    }
}
