using PruebaTecnicaCsti.Domain.Entities;

namespace PruebaTecnicaCsti.Application.Features.Users.Dtos;

public static class UserMappings
{
    public static UserDto ToDto(this User user)
    {
        return new UserDto(
            user.Id,
            user.Email,
            user.IsActive,
            user.CreatedAtUtc,
            user.UpdatedAtUtc,
            user.CreatedBy,
            user.UpdatedBy);
    }
}
