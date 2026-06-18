namespace PruebaTecnicaCsti.Application.Common.Security;

public sealed record AuthToken(string Token, DateTime ExpiresAtUtc);
