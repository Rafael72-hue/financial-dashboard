namespace backend.Contracts.Auth;
public sealed record LoginRequest
(
    string? Name,
    string? Email,
    string Password
);
