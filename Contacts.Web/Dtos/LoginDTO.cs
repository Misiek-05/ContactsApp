namespace Contacts.Web.Dtos
{
    /// <summary>
    /// Client-side DTO holding user login credentials.
    /// </summary>
    public class LoginDTO
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
