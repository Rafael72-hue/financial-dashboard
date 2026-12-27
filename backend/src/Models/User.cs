using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public class User
    {
        public Guid Id {get; set;}

        [Required(ErrorMessage = "Name is required.")]
        [RegularExpression(@"^\s*\S+(?:\s+\S+)+\s*$", ErrorMessage = "Please enter at least a first and last name.")]
        public string Name {get;set;} = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email {get;set;} = string.Empty;
        public DateTimeOffset CreatedAt {get;set;}
        public required string HashedPassword {get;set;}
        public bool Active {get;set;}
    }
}