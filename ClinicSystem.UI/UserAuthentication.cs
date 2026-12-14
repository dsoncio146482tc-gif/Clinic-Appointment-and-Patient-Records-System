
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;

namespace ClinicSystem.UI
{
    public class DemoAccount
    {
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string FullName { get; set; }
        public string Initials { get; set; }
        public UserRole Role { get; set; }
        public bool IsActive { get; set; }
        public int UserId { get; set; }
    }

    public static class UserAuthentication
    {
        private const int MaxIterations = 1000000;

        public static DemoAccount Authenticate(
            string username,
            string password)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrEmpty(password))
            {
                return null;
            }

            username = username.Trim();

            if (username.Length > 50)
                return null;

            var setting =
                ConfigurationManager.ConnectionStrings["ClinicDB"];

            if (setting == null ||
                string.IsNullOrWhiteSpace(setting.ConnectionString))
            {
                throw new InvalidOperationException(
                    "ClinicDB connection string was not found in App.config.");
            }

            using (SqlConnection connection =
                new SqlConnection(setting.ConnectionString))
            {
                connection.Open();

                const string query = @"
                    SELECT
                        u.UserId,
                        u.Username,
                        u.PasswordHash,
                        u.FullName,
                        u.IsActive,
                        r.RoleId
                    FROM dbo.Users AS u
                    INNER JOIN dbo.Roles AS r
                        ON u.RoleId = r.RoleId
                    WHERE u.Username = @Username;";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@Username", SqlDbType.NVarChar, 50)
                        .Value = username;

                    using (SqlDataReader reader =
                        command.ExecuteReader())
                    {
                        if (!reader.Read())
                            return null;

                        if (!Convert.ToBoolean(reader["IsActive"]))
                            return null;

                        string storedHash =
                            Convert.ToString(reader["PasswordHash"]);

                        if (!VerifyPassword(password, storedHash))
                            return null;

                        int roleId =
                            Convert.ToInt32(reader["RoleId"]);

                        UserRole role;

                        switch (roleId)
                        {
                            case 1:
                                role = UserRole.Administrator;
                                break;

                            case 2:
                                role = UserRole.Receptionist;
                                break;

                            case 3:
                                role = UserRole.Provider;
                                break;

                            default:
                                return null;
                        }

                        string fullName =
                            Convert.ToString(reader["FullName"]);

                        return new DemoAccount
                        {
                            UserId = Convert.ToInt32(reader["UserId"]),
                            Username = Convert.ToString(reader["Username"]),
                            PasswordHash = storedHash,
                            FullName = fullName,
                            Initials = GetInitials(fullName),
                            Role = role,
                            IsActive = true
                        };
                    }
                }
            }
        }

        private static bool VerifyPassword(
            string password,
            string storedHash)
        {
            try
            {
                if (string.IsNullOrEmpty(password) ||
                    string.IsNullOrWhiteSpace(storedHash))
                {
                    return false;
                }

                string[] parts = storedHash.Split('$');

                if (parts.Length != 4 ||
                    parts[0] != "PBKDF2-SHA256")
                {
                    return false;
                }

                int iterations;

                if (!int.TryParse(parts[1], out iterations))
                    return false;

                if (iterations < 10000 ||
                    iterations > MaxIterations)
                {
                    return false;
                }

                byte[] salt =
                    Convert.FromBase64String(parts[2]);

                byte[] expectedHash =
                    Convert.FromBase64String(parts[3]);

                if (salt.Length < 8 ||
                    expectedHash.Length < 16 ||
                    expectedHash.Length > 64)
                {
                    return false;
                }

                using (var pbkdf2 = new Rfc2898DeriveBytes(
                    password,
                    salt,
                    iterations,
                    HashAlgorithmName.SHA256))
                {
                    byte[] actualHash =
                        pbkdf2.GetBytes(expectedHash.Length);

                    return FixedTimeEquals(
                        actualHash,
                        expectedHash);
                }
            }
            catch (FormatException)
            {
                return false;
            }
            catch (ArgumentException)
            {
                return false;
            }
            catch (CryptographicException)
            {
                return false;
            }
        }

        private static bool FixedTimeEquals(
            byte[] a,
            byte[] b)
        {
            if (a == null || b == null ||
                a.Length != b.Length)
            {
                return false;
            }

            int difference = 0;

            for (int i = 0; i < a.Length; i++)
                difference |= a[i] ^ b[i];

            return difference == 0;
        }

        private static string GetInitials(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return "U";

            string[] names = fullName.Trim().Split(
                new[] { ' ' },
                StringSplitOptions.RemoveEmptyEntries);

            if (names.Length == 1)
            {
                return names[0]
                    .Substring(0, 1)
                    .ToUpperInvariant();
            }

            return (
                names[0].Substring(0, 1) +
                names[names.Length - 1].Substring(0, 1)
            ).ToUpperInvariant();
        }
    }
}
