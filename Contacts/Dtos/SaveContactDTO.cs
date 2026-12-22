using System.ComponentModel.DataAnnotations;

namespace Contacts.Dtos
{
    /// <summary>
    /// Input DTO used for creating and updating contacts with data validation rules.
    /// </summary>
    public class SaveContactDTO
    {
        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        // Password complexity rule: at least 8 characters, lowercase, uppercase, and digit.
        // Optional when updating an existing contact (if omitted, existing password hash is kept).
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,}$",
            ErrorMessage = "Hasło musi mieć min. 8 znaków, wielką i małą literę oraz cyfrę.")]
        public string? Password { get; set; }

        [Required]
        public DateOnly BirthDate { get; set; }

        [Required]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public int CategoryId { get; set; }

        public int? SubcategoryId { get; set; }
        public string? CustomSubcategory { get; set; }
    }
}
