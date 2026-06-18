using PruebaTecnicaCsti.Domain.Common;

namespace PruebaTecnicaCsti.Domain.Entities;

public sealed class User : BaseAuditableEntity
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;

    public static User Create(string email, string password)
    {
        return new User
        {
            Email = email.Trim().ToLowerInvariant(),
            Password = password
        };
    }

    public void UpdateDetails(string email, string? password)
    {
        Email = email.Trim().ToLowerInvariant();

        if (!string.IsNullOrWhiteSpace(password))
        {
            Password = password;
        }
    }

    public void SoftDelete()
    {
        IsActive = false;
    }
}
