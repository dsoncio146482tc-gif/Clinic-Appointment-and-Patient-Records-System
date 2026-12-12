namespace ClinicSystem.UI
{
    /// <summary>
    /// Holds "who is logged in" so the screens can show the right menus.
    /// The login form fills this in after the credentials are verified.
    /// </summary>
    public static class UiSession
    {
        public static UserRole Role = UserRole.Receptionist;
        public static string UserName = "Front Desk User";
        public static string Initials = "FD";

        public static void SignIn(DemoAccount account)
        {
            Role = account.Role;
            UserName = account.FullName;
            Initials = account.Initials;
        }
    }
}