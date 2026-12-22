namespace Contacts.Models
{
    /// <summary>
    /// Dictionary entity representing a contact category stored in the database (e.g., Sluzbowy, Prywatny, Inny).
    /// </summary>
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
