using backend.Contracts.Auth;

namespace backend.Interfaces;

public interface IAuthService
{
    Task<UserResponse> CreateUserAsync(
        CreateUserRequest request,
        CancellationToken cancellationToken
    );
}