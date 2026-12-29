using backend.Contracts.Auth;
using backend.Models;

namespace backend.Interfaces;

public interface IAuthService
{
    Task<UserResponse> CreateUserAsync(
        CreateUserRequest request,
        CancellationToken cancellationToken
    );

    Task<User> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken
    );

    Task<User?> GetUserById(
        Guid userId,
        CancellationToken cancellationToken
    );

}