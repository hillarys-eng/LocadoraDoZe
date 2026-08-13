using LocadoraZe.API.Controllers.Models;
using LocadoraZe.API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LocadoraZe.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocacoesController : ControllerBase
    {

        private readonly AppDbContext _context;

        public LocacoesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Locacoes>>>
            GetLocacoes()
        {
            return await _context.Locacoes.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Locacoes>> PostLocacao(Locacoes locacao)
        {

            var patinete = await _context.Patinetes
                .FindAsync(locacao.id_Patinete);

            if (patinete == null)
            {
                return BadRequest("O ID do patinete informado não existe.");
            }


            var cliente = await _context.Clientes
                .FindAsync(locacao.id_Cliente);

            if (cliente == null)
            {
                return BadRequest("O ID do cliente informado não existe.");
            }

            _context.Locacoes.Add(locacao);
            await _context.SaveChangesAsync();

            return Ok("Locação adicionada");

        }


    }
}