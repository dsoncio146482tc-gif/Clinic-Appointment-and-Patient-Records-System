using System;
using System.Security.Cryptography;
using System.Text;

namespace ClinicSystem.UI
{
    public class DemoAccount
    {
        public string Username;
        public string PasswordHash;
        public string FullName;
        public string Initials;
        public UserRole Role;
        public bool IsActive;
    }

    public static class DemoAuth
    {
        private static readonly DemoAccount[] Accounts =
        {
            new DemoAccount
            {
                Username = "admin",
                PasswordHash = "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9",
                FullName = "Admin User",
                Initials = "AU",
                Role = UserRole.Administrator,
                IsActive = true
            }
        };

        public static DemoAccount Authenticate(string username, string password)
        {
            string hash = Hash(password);
            foreach (DemoAccount a in Accounts)
            {
                if (a.IsActive
                    && string.Equals(a.Username, username, StringComparison.OrdinalIgnoreCase)
                    && a.PasswordHash == hash)
                    return a;
            }
            return null;
        }

        private static string Hash(string text)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(text));
                var sb = new StringBuilder();
                foreach (byte b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}