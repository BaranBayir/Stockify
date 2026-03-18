using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Core
{
    public static class SecurityHelper
    {
        public static string HashPassword(string password)
        {
            using (SHA256 sHA = SHA256.Create())
            {
                byte[] bytes = sHA.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder HashPassword = new StringBuilder();

                foreach(byte b in bytes)
                {
                    HashPassword.Append(b.ToString("x2"));
                }

                return HashPassword.ToString();
            }
        }
    }
}
