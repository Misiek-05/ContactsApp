namespace Contacts.Dtos
{
    /// <summary>
    /// Lightweight DTO containing basic contact data displayed on the public contacts list.
    /// </summary>
    public class ContactDTO
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
    }
}
