namespace UserCrudUI.Models;

public class UserModel
{
    public Guid Id { get; set; }

    public string Username { get; set; }

    public string Email { get; set; }

    public bool IsActive { get; set; }
}