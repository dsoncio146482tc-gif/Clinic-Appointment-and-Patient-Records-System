namespace ClinicSystem.UI
{
    /// <summary>
    /// UI-only holder for "who is logged in" so the screens can show the right menus.
    /// There is no real authentication yet; the Login form just fills this in.
    /// </summary>
    public static class UiSession
    {
        public static UserRole Role = UserRole.Receptionist;
        public static string UserName = "Front Desk User";
        public static string Initials = "FD";

        public static void SignInAs(UserRole role)
        {
            Role = role;
            switch (role)
            {
                case UserRole.Administrator: UserName = "Admin User"; Initials = "AU"; break;
                case UserRole.Provider: UserName = "Dr. Sample One"; Initials = "DS"; break;
                default: UserName = "Front Desk User"; Initials = "FD"; break;
            }
        }
    }
}
