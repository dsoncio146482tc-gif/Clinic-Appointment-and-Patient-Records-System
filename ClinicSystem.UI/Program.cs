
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
    }
}
