using VoidAurora.Models;

namespace VoidAurora.Infrastructure;

public static class AppSession
{
    public static User? CurrentUser { get; private set; }

    public static bool IsAuthorized => CurrentUser is not null;
    public static bool IsAdmin => string.Equals(CurrentUser?.Role?.Name, "Admin", StringComparison.OrdinalIgnoreCase);

    public static void SignIn(User user) => CurrentUser = user;

    public static void SignOut() => CurrentUser = null;
}
