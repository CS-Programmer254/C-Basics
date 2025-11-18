using C_Basics.Models.User;
namespace C_Basics.Extensions;
public static class UserExtensions
{
    public static void PrintUserInfo(this User user)
    {
        Console.WriteLine(user.FullName());

    }
}
