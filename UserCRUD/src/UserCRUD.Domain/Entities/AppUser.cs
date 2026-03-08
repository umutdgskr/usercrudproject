namespace UserCRUD.Domain.Entities;

public class AppUser
{
    public Guid Id { get; private set; }

    public string Username { get; private set; }

    public string Email { get; private set; }

    public string PasswordHash { get; private set; }

    public bool IsActive { get; private set; }

    private AppUser()
    {
        // EF Core için gerekli
    }

    public AppUser(string username, string email, string passwordHash)
    {
        Id = Guid.NewGuid();

        SetUsername(username);
        SetEmail(email);

        PasswordHash = passwordHash;
        IsActive = true;
    }

    public void SetUsername(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username boş olamaz");

        Username = username;
    }

    public void SetEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email boş olamaz");

        Email = email;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}