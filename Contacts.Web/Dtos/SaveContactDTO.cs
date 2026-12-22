using System.ComponentModel.DataAnnotations;

namespace Contacts.Web.Dtos
{
    /// <summary>
    /// Client-side form model used for creating and editing contacts with DataAnnotations validation.
    /// </summary>
    public class SaveContactDTO
    {
        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        // Enforces minimum password complexity (8+ chars, lowercase, uppercase, digit)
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
