namespace Contacts.Models
{
    /// <summary>
    /// Database entity representing a single contact entry and its credentials.
    /// </summary>
    public class Contact
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateOnly BirthDate { get; set; }
        public string Phone { get; set; } = string.Empty;

        /// <summary>
        /// Cryptographic password hash generated via ASP.NET Core PasswordHasher.
        /// </summary>
        public string PasswordHashed { get; set; } = string.Empty;

        // Foreign key and navigation property to the Category dictionary
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        // Optional foreign key to Subcategory dictionary (used only when Category is "Sluzbowy")
        public int? SubcategoryId { get; set; }
        public Subcategory? Subcategory { get; set; }

        // Optional free-text subcategory (used only when Category is "Inny")
        public string? CustomSubcategory { get; set; }
    }
}
