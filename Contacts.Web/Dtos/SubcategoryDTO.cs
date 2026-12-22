namespace Contacts.Web.Dtos
{
    /// <summary>
    /// Client-side DTO representing a predefined business subcategory fetched from the API dictionary.
    /// </summary>
    public class SubcategoryDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
