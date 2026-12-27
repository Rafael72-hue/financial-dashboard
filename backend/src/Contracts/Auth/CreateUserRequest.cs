namespace backend.Contracts.Auth
{
    public sealed record CreateUserRequest(
        string Name,
        string Email,
        string Password
    );
}