using backend.Contracts.Auth;
using backend.Data;
using backend.Interfaces;
using backend.Models;
using Microsoft.AspNetCore.Identity;

namespace backend.Services;

public sealed class AuthService(AppDbContext db, IPasswordHasher<User> passwordHasher) : IAuthService
{
    public async Task<UserResponse> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name) ||
            string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            throw new Exception("missing information!");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Email = request.Email,
            CreatedAt = DateTimeOffset.UtcNow,
            Active = true,
            HashedPassword = passwordHasher.HashPassword(new User(), request.Password)
        };

        db.Users.Add(user);

        await db.SaveChangesAsync(cancellationToken);

        return new UserResponse(
            user.Id,
            user.Name,
            user.Email,
            user.CreatedAt,
            user.Active
        );
    }
}
