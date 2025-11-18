namespace C_Basics.Models.User;

public partial class User
{
    public Guid UserId { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
}
