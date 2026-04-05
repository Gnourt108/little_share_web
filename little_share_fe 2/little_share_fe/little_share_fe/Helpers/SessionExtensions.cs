namespace little_share_fe.Helpers
{
    public static class SessionExtensions
    {
        public static bool IsAuthenticated(this ISession session)
        {
            return !string.IsNullOrEmpty(session.GetString("Token"));
        }

        public static string GetUserRole(this ISession session)
        {
            return session.GetString("UserRole") ?? "";
        }

        public static int GetUserId(this ISession session)
        {
            return session.GetInt32("UserId") ?? 0;
        }

        public static string GetUserName(this ISession session)
        {
            return session.GetString("UserName") ?? "";
        }

        public static int GetUserPoints(this ISession session)
        {
            var pointsStr = session.GetString("UserPoints");
            return int.TryParse(pointsStr, out var points) ? points : 0;
        }
    }
}
