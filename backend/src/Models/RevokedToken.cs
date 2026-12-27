namespace backend.Models;

public sealed class RevokedToken
{
    public string Jti { get; set; } = string.Empty;
    public DateTimeOffset ExpiresAt { get; set; }
}
