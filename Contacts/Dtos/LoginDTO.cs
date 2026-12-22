namespace Contacts.Dtos
{
    /// <summary>
    /// Request DTO containing user credentials for authentication.
    /// </summary>
    public class LoginDTO
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
