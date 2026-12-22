namespace Contacts.Web.Dtos
{
    /// <summary>
    /// Client-side DTO receiving the authenticated email and JWT Bearer token from the API.
    /// </summary>
    public class LoginResponseDTO
    {
        public string Email { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
    }
}
