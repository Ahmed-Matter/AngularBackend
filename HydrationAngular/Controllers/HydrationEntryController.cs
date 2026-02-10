using HydrationAngular.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HydrationAngular.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HydrationEntryController : ControllerBase
    {
        private readonly HydrationDbContext _context;
        public HydrationEntryController(HydrationDbContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _context.HydrationEntries.ToListAsync());

        [HttpPost]
        public async Task<IActionResult> Post(HydrationEntry entry)
        {
            _context.HydrationEntries.Add(entry);
            await _context.SaveChangesAsync();
            return Ok(entry);
        }
    }
}
