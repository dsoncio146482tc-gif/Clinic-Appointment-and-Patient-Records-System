using System;
using System.Windows.Forms;
using ClinicSystem.UI.Forms;

namespace ClinicSystem.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Login -> main window. Logout returns to the login form.
            while (true)
            {
                using (var login = new frmLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        return;
                }

                var main = new frmMain();
                Application.Run(main);
                if (!main.LoggedOut)
                    return;
            }
        }
    }
}
