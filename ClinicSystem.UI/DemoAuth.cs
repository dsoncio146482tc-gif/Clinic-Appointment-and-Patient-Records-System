using System;
using System.Security.Cryptography;
using System.Text;

namespace ClinicSystem.UI
{
    /// <summary>One login account. Mirrors the Users table: Username, PasswordHash, FullName, Role, IsActive.</summary>
    public class DemoAccount
    {
        public string Username;
        public string PasswordHash;
        public string FullName;
        public string Initials;
        public UserRole Role;
        public bool IsActive;
    }

    /// <summary>
    /// TEMPORARY hard-coded accounts so login works before the database exists.
    /// Later, replace the body of Authenticate() with a call to UserManager.Authenticate().
    /// </summary>
    public static class DemoAuth
    {
        private static readonly DemoAccount[] Accounts =
        {
            new DemoAccount
            {
                Username = "admin",
                // SHA-256 of "admin123" (demo only)
                PasswordHash = "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9",
                FullName = "Admin User",
                Initials = "AU",
                Role = UserRole.Administrator,
                IsActive = true
            },
            new DemoAccount
            {
                Username = "frontdesk1",
                // SHA-256 of "front123" (demo only)
                PasswordHash = "4a92475e32cef713e47a3dcb24925f3df0adc20d87d8156f7bf0e0eba5c3d2db",
                FullName = "Front Desk User",
                Initials = "FD",
                Role = UserRole.Receptionist,
                IsActive = true
            },
            new DemoAccount
            {
                Username = "dr.sample1",
                // SHA-256 of "provider123" (demo only)
                PasswordHash = "9b2c10630357580c811cc0ffa701ac91901c9075b00dd0e0c9cb240b7b27f898",
                FullName = "Dr. Sample One",
                Initials = "DS",
                Role = UserRole.Provider,
                IsActive = true
            }
        };

        /// <summary>Returns the matching active account, or null if the credentials are wrong.</summary>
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