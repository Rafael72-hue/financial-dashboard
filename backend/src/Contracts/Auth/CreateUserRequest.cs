using System.ComponentModel.DataAnnotations;

namespace backend.Contracts.Auth;

public sealed record CreateUserRequest(
    [Required(ErrorMessage = "Name is required.")]
    [RegularExpression(@"^\s*\S+(?:\s+\S+)+\s*$", ErrorMessage = "Please enter at least a first and last name.")]
    string Name,
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    string Email,
    [RegularExpression(@"\A(?=.{8,}\z)(?=.*\p{L})(?=.*\p{N})(?=.*[\p{P}\p{S}]).*\z", ErrorMessage = "A senha deve ter pelo menos 8 caracteres, uma letra, um número e um símbolo.")]
    string Password
);
