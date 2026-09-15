namespace GiveTrack
{
    /// <summary>
    /// Holds the currently logged-in user for the lifetime of the app session.
    /// Set once in LoginForm after a successful Authenticate() call; read by any
    /// screen that needs to know who's logged in (e.g. LoggedByUserId on a donation).
    /// </summary>
    public static class Session
    {
        public static Models.User CurrentUser { get; set; }
    }
}
