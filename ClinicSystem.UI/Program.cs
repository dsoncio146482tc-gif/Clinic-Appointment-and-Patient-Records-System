
using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using ClinicSystem.UI.Forms;
using ClinicSystem.UI.Data;

namespace ClinicSystem.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Check database availability before starting the application.
            if (!CheckDatabaseConnection())
                return;

            // Login -> Main Window -> Login after logout.
            while (true)
            {
                using (frmLogin login = new frmLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        return;
                }

                using (frmMain main = new frmMain())
                {
                    Application.Run(main);

                    // Exit if the user closed the main window
                    // instead of selecting Logout.
                    if (!main.LoggedOut)
                        return;
                }
            }
        }

        private static bool CheckDatabaseConnection()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();
                }

                return true;
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "The clinic database is currently unavailable.\n\n" +
                    "Please make sure SQL Server LocalDB is running " +
                    "and the ClinicDB database is accessible.",
                    "Database Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "The application could not initialize its database connection.\n\n" +
                    "Please check the database configuration or contact the system administrator.",
                    "Application Startup Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }
    }
}
