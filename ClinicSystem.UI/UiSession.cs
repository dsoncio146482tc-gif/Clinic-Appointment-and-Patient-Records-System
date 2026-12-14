namespace ClinicSystem.UI
{
    public static class UiSession
    {
        public static int UserId = 0;
        public static UserRole Role = UserRole.Receptionist;
        public static string UserName = "Front Desk User";
        public static string Initials = "FD";

        public static void SignIn(DemoAccount account)
        {
            UserId = account.UserId;
            Role = account.Role;
            UserName = account.FullName;
            Initials = account.Initials;
        }
    }
}