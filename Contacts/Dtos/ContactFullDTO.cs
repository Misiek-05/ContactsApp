namespace Contacts.Dtos
{
    /// <summary>
    /// Detailed DTO exposing full contact properties (excluding password hash).
    /// </summary>
    public class ContactFullDTO
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateOnly BirthDate { get; set; }
        public string Phone { get; set; } = string.Empty;

        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;

        public int? SubcategoryId { get; set; }
        public string? SubcategoryName { get; set; }

        public string? CustomSubcategoryName { get; set; }
    }
}
