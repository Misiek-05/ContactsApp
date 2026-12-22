namespace Contacts.Models
{
    /// <summary>
    /// Dictionary entity representing a predefined business subcategory stored in the database (e.g., Szef, Klient).
    /// </summary>
    public class Subcategory
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
