using PruebaTecnicaCsti.Application.Common.Security;
using PruebaTecnicaCsti.Domain.Entities;

namespace PruebaTecnicaCsti.Application.Abstractions.Authentication;

public interface IJwtTokenGenerator
{
    AuthToken Generate(User user);
}
