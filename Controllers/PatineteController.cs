using LocadoraZe.API.Controllers.Models;
using LocadoraZe.API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LocadoraZe.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatinetesController : ControllerBase
    {

        private readonly AppDbContext _context;

        public PatinetesController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Patinetes>>>
            GetPatinete()
        {
            return await _context.Patinetes.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Patinetes>> PostPatinete(Patinetes patinete)
        {
            _context.Patinetes.Add(patinete);
            await _context.SaveChangesAsync();
            return Ok("Patinete adicionado");
        }

    }
}