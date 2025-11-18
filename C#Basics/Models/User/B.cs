namespace C_Basics.Models.User;
public partial class User
{
    public string FullName()=> $"{FirstName?.Trim()} {LastName?.Trim()}".Trim(); 
}
