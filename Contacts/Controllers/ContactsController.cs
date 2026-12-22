using Contacts.Data;
using Contacts.Dtos;
using Contacts.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Contacts.Controllers
{
    /// <summary>
    /// REST API controller providing CRUD operations for managing contacts.
    /// Read endpoints are public; write endpoints require JWT Bearer authentication.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class ContactsController : ControllerBase
    {
        private readonly AppDbContext context;

        public ContactsController(AppDbContext context)
        {
            this.context = context;
        }

        /// <summary>
        /// Returns a list of all contacts containing basic summary information (accessible without authentication).
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<ContactDTO>>> GetContacts()
        {
            var contacts = await context.Contacts
                .Select(c => new ContactDTO
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    Email = c.Email,
                    CategoryName = c.Category != null ? c.Category.Name : string.Empty
                })
                .ToListAsync();

            return Ok(contacts);
        }

        /// <summary>
        /// Returns full details of a specific contact by its identifier (accessible without authentication).
        /// </summary>
        [HttpGet("{Id}")]
        public async Task<ActionResult<ContactFullDTO>> GetContactId(int Id)
        {
            var contact = await context.Contacts
                .Where(c => c.Id == Id)
                .Select(c => new ContactFullDTO
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    Email = c.Email,
                    BirthDate = c.BirthDate,
                    Phone = c.Phone,
                    CategoryId = c.CategoryId,
                    CategoryName = c.Category != null ? c.Category.Name : string.Empty,
                    SubcategoryId = c.SubcategoryId,
                    SubcategoryName = c.Subcategory != null ? c.Subcategory.Name : string.Empty,
                    CustomSubcategoryName = c.CustomSubcategory != null ? c.CustomSubcategory : string.Empty
                })
                .FirstOrDefaultAsync();

            if (contact == null)
                return NotFound();

            return Ok(contact);
        }

        /// <summary>
        /// Creates a new contact after validating uniqueness, category rules, and hashing the password.
        /// Requires an authenticated user.
        /// </summary>
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> SaveContact(SaveContactDTO dto)
        {
            var contact = new Contact();
            var hasher = new PasswordHasher<Contact>();

            // Ensure email and phone number are unique across all contacts
            if (await context.Contacts.AnyAsync(d => d.Email == dto.Email))
                return BadRequest("Email Zajęty");

            if (await context.Contacts.AnyAsync(d => d.Phone == dto.Phone))
                return BadRequest("Telefon Zajęty");

            if (string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest("Brak hasła.");

            // Validate selected category and apply subcategory rules based on category type
            var category = await context.Categories.FindAsync(dto.CategoryId);
            if (category == null)
                return BadRequest("Nieprawidłowa kategoria.");

            switch (category.Name)
            {
                case "Sluzbowy":
                    // Business contacts require a valid predefined subcategory from the dictionary
                    var subcategory = await context.Subcategories.FindAsync(dto.SubcategoryId);
                    if (dto.SubcategoryId == null || subcategory == null)
                        return BadRequest("Nieprawidłowa podkategoria");
                    contact.SubcategoryId = dto.SubcategoryId;
                    contact.CustomSubcategory = null;
                    break;
                case "Prywatny":
                    // Private contacts do not have any subcategory
                    contact.CustomSubcategory = null;
                    contact.SubcategoryId = null;
                    break;
                case "Inny":
                    // "Other" contacts require a custom user-provided subcategory text
                    if (string.IsNullOrWhiteSpace(dto.CustomSubcategory))
                        return BadRequest("Wpisz nazwę podkategorii");
                    contact.CustomSubcategory = dto.CustomSubcategory;
                    contact.SubcategoryId = null;
                    break;
                default:
                    break;
            }

            // Map properties and hash the plaintext password before persisting to the database
            contact.FirstName = dto.FirstName;
            contact.LastName = dto.LastName;
            contact.BirthDate = dto.BirthDate;
            contact.Email = dto.Email;
            contact.Phone = dto.Phone;
            contact.CategoryId = dto.CategoryId;
            contact.PasswordHashed = hasher.HashPassword(contact, dto.Password);

            context.Contacts.Add(contact);
            await context.SaveChangesAsync();

            return Ok();
        }

        /// <summary>
        /// Updates an existing contact by identifier. Password hash is updated only if a new password is provided.
        /// Requires an authenticated user.
        /// </summary>
        [Authorize]
        [HttpPut("{Id}")]
        public async Task<IActionResult> EditContact(int Id, SaveContactDTO dto)
        {
            var contact = await context.Contacts.FindAsync(Id);
            var hasher = new PasswordHasher<Contact>();

            if (contact == null)
                return NotFound("Nie ma kontaktu o podanym ID");

            // Check uniqueness excluding the contact currently being edited
            if (await context.Contacts.AnyAsync(d => d.Email == dto.Email && d.Id != Id))
                return BadRequest("Email Zajęty");

            if (await context.Contacts.AnyAsync(d => d.Phone == dto.Phone && d.Id != Id))
                return BadRequest("Telefon Zajęty");

            // Validate category and subcategory consistency
            var category = await context.Categories.FindAsync(dto.CategoryId);
            if (category == null)
                return BadRequest("Nieprawidłowa kategoria.");

            switch (category.Name)
            {
                case "Sluzbowy":
                    var subcategory = await context.Subcategories.FindAsync(dto.SubcategoryId);
                    if (dto.SubcategoryId == null || subcategory == null)
                        return BadRequest("Nieprawidłowa podkategoria");
                    contact.SubcategoryId = dto.SubcategoryId;
                    contact.CustomSubcategory = null;
                    break;
                case "Prywatny":
                    contact.CustomSubcategory = null;
                    contact.SubcategoryId = null;
                    break;
                case "Inny":
                    if (string.IsNullOrWhiteSpace(dto.CustomSubcategory))
                        return BadRequest("Wpisz nazwę podkategorii");
                    contact.CustomSubcategory = dto.CustomSubcategory;
                    contact.SubcategoryId = null;
                    break;
                default:
                    break;
            }

            // Re-hash password only when the user entered a new one
            if (!string.IsNullOrWhiteSpace(dto.Password))
                contact.PasswordHashed = hasher.HashPassword(contact, dto.Password);

            contact.FirstName = dto.FirstName;
            contact.LastName = dto.LastName;
            contact.BirthDate = dto.BirthDate;
            contact.Email = dto.Email;
            contact.Phone = dto.Phone;
            contact.CategoryId = dto.CategoryId;

            await context.SaveChangesAsync();

            return Ok();
        }

        /// <summary>
        /// Deletes an existing contact by identifier. Requires an authenticated user.
        /// </summary>
        [Authorize]
        [HttpDelete("{Id}")]
        public async Task<IActionResult> DeleteContact(int Id)
        {
            var contact = await context.Contacts.FindAsync(Id);
            if (contact == null)
                return NotFound("Nie ma kontaktu o podanym ID");

            context.Contacts.Remove(contact);
            await context.SaveChangesAsync();
            return Ok();
        }
    }
}
