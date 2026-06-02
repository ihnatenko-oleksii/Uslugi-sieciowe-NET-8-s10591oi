using BlogCMS.Models;

namespace BlogCMS.Constants;

public static class UserConstants
{
    public static List<LoginModel> Users { get; } =
    [
        new()
        {
            Username = "Grzegorz",
            Password = "TajneHaslo_1234",
            Role = "Admin"
        }
    ];
}
