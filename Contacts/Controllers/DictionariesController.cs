using Contacts.Data;
using Contacts.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Contacts.Controllers
{
    /// <summary>
    /// REST API controller exposing database-stored dictionary values (categories and subcategories).
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class DictionariesController : ControllerBase
    {
        private readonly AppDbContext context;

        public DictionariesController(AppDbContext context)
        {
            this.context = context;
        }

        /// <summary>
        /// Retrieves all contact categories from the database.
        /// </summary>
        [HttpGet("categories")]
        public async Task<ActionResult<List<Category>>> GetCategories()
        {
            var categories = await context.Categories.ToListAsync();
            return Ok(categories);
        }

        /// <summary>
        /// Retrieves all predefined business subcategories from the database.
        /// </summary>
        [HttpGet("subcategories")]
        public async Task<ActionResult<List<Subcategory>>> GetSubcategories()
        {
            var subcategories = await context.Subcategories.ToListAsync();
            return Ok(subcategories);
        }
    }
}
