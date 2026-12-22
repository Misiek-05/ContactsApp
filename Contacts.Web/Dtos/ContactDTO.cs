namespace Contacts.Web.Dtos
{
    /// <summary>
    /// Client-side DTO containing basic contact fields displayed in the main contacts table.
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
