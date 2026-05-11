namespace OrderTrack.Infrastructure
{
    public static class AppSession
    {
        public static int UserId { get; set; }
        public static string UserName { get; set; }
        public static string RoleName { get; set; }

        public static void Clear()
        {
            UserId = 0;
            UserName = string.Empty;
            RoleName = string.Empty;
        }
    }
}
