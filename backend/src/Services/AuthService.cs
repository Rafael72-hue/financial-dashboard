using backend.Contracts.Auth;
using backend.Data;
using backend.Interfaces;
using backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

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

        // Create user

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
    
    public async Task<User> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name) &&
            string.IsNullOrWhiteSpace(request.Email))
        {
            throw new Exception("Name or Email can't be null!");
        }

        if (string.IsNullOrWhiteSpace(request.Password))
        {
            throw new Exception("Password can't be null");
        }
        var user = await db.Users.FirstOrDefaultAsync(u => 
            (!string.IsNullOrWhiteSpace(request.Email) && u.Email == request.Email) ||
            (!string.IsNullOrWhiteSpace(request.Name) && u.Name == request.Name),
            cancellationToken
        );

        if (user is null)
        {
            throw new Exception("User not found!");
        }

        if (!user.Active)
        {
            throw new Exception("User not active!");
        }

        var passwordResult = passwordHasher.VerifyHashedPassword(
            user,
            user.HashedPassword,
            request.Password
        );

        if (passwordResult == PasswordVerificationResult.Failed)
        {
            throw new Exception("Wrong password!");
        }
        
        return user;
    }

    public Task<User?> GetUserById(Guid userId, CancellationToken cancellationToken) =>
        db.Users.FirstOrDefaultAsync(user => user.Id == userId, cancellationToken);
}
