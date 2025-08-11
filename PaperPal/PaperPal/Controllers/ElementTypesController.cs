using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PaperPal.Data;
using PaperPal.Shared.Models;

namespace PaperPal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ElementTypesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ElementTypesController(AppDbContext db) => _db = db;

        //returns all the elements in ElementTypes.
        [HttpGet]
        public async Task<IEnumerable<ElementTypeBase>> GetElements()
        {
            return await _db.ElementTypes.ToListAsync();
        }

        //returns all the catefories in the elements in ElementTypes.
        [HttpGet]
        public async Task<IEnumerable<string>> GetCategories()
        {
            return await _db.ElementTypes
                             .Select(e => e.Category)
                             .Distinct()
                             .ToListAsync();
        }

        //returns all the elements in the category in ElementTypes.
        [HttpGet]
        public async Task<IEnumerable<ElementTypeBase>> GetElmentsByCategory(string category)
        {
            return await _db.ElementTypes
                             .Where(e => e.Category == category)
                             .Distinct()
                             .ToListAsync();
        }
    }
}
