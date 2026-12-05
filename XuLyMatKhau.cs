using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace quan_ly_honda
{
    internal class XuLyMatKhau
    {
        public static string BamMatKhau(string matKhau)
        {
            byte[] salt = new byte[16];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(
                matKhau, salt, 600000, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(32);

                return Convert.ToBase64String(salt) + ":" +
                       Convert.ToBase64String(hash);
            }
        }

        public static bool KiemTra(string matKhau, string daLuu)
        {
            string[] parts = daLuu.Split(':');

            if (parts.Length != 2)
                return false;

            byte[] salt = Convert.FromBase64String(parts[0]);

            using (var pbkdf2 = new Rfc2898DeriveBytes(
                matKhau, salt, 600000, HashAlgorithmName.SHA256))
            {
                string hash = Convert.ToBase64String(
                    pbkdf2.GetBytes(32));

                return hash == parts[1];
            }
        }
    }
}
