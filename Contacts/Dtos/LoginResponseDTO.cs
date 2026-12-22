namespace Contacts.Dtos
{
    /// <summary>
    /// Response DTO returned after successful authentication containing the signed JWT token.
    /// </summary>
    public class LoginResponseDTO
    {
        public string Email { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
    }
}
