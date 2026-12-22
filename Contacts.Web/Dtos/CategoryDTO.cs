namespace Contacts.Web.Dtos
{
    /// <summary>
    /// Client-side DTO representing a contact category fetched from the API dictionary.
    /// </summary>
    public class CategoryDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
