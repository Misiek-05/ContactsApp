using Contacts.Data;
using Contacts.Dtos;
using Contacts.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Contacts.Controllers
{
    /// <summary>
    /// REST API controller handling user authentication and JWT token generation.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext context;
        private readonly IConfiguration configuration;

        public AuthController(AppDbContext context, IConfiguration configuration)
        {
            this.context = context;
            this.configuration = configuration;
        }

        /// <summary>
        /// Authenticates a user by email and password and issues a signed JWT Bearer token.
        /// </summary>
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDTO>> LoginIn(LoginDTO dto)
        {
            LoginResponseDTO login = new LoginResponseDTO();
            var hasher = new PasswordHasher<Contact>();

            // Look up the user record by unique email address
            var contact = await context.Contacts.FirstOrDefaultAsync(c => c.Email == dto.Email);

            // Return a generic 401 response when email does not exist to prevent user enumeration
            if (contact == null)
                return Unauthorized("Zły Email lub Hasło");

            // Verify provided password against the stored cryptographic hash
            if (hasher.VerifyHashedPassword(contact, contact.PasswordHashed, dto.Password) == PasswordVerificationResult.Failed)
                return Unauthorized("Zły Email lub Hasło");

            // Embed user identity claims inside the JWT payload
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Email, dto.Email),
                new Claim(ClaimTypes.NameIdentifier, contact.Id.ToString())
            };

            // Sign and generate the JWT token using HMAC-SHA512
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration.GetValue<string>("JWT:Key")!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);
            var securityToken = new JwtSecurityToken(
                issuer: configuration.GetValue<string>("JWT:Issuer"),
                audience: configuration.GetValue<string>("JWT:Audience"),
                claims: claims,
                expires: DateTime.UtcNow.AddDays(2),
                signingCredentials: creds
            );

            login.Token = new JwtSecurityTokenHandler().WriteToken(securityToken);
            login.Email = dto.Email;

            return Ok(login);
        }
    }
}
