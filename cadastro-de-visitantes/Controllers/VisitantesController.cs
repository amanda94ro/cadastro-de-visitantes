using Microsoft.AspNetCore.Mvc;
using cadastro_de_visitantes.Models;
using cadastro_de_visitantes.Data;
using Microsoft.EntityFrameworkCore;

namespace cadastro_de_visitantes.Controllers
{
    [ApiController]
    [Route("visitantes")]
    public class VisitantesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VisitantesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Visitante>>> GetAll()
        {
            return await _context.Visitantes.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Visitante>> GetById(int id)
        {
            var visitante = await _context.Visitantes.FindAsync(id);
            if (visitante == null)
                return NotFound();

            return visitante;
        }

        [HttpPost]
        public async Task<ActionResult<Visitante>> Create([FromBody] Visitante visitante)
        {
            visitante.DataVisita = DateTime.Now;

            _context.Visitantes.Add(visitante);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = visitante.Id }, visitante);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Visitante visitanteAtualizado)
        {
            var visitante = await _context.Visitantes.FindAsync(id);
            if (visitante == null)
                return NotFound();

            visitante.Nome = visitanteAtualizado.Nome;
            visitante.Documento = visitanteAtualizado.Documento;
            visitante.Motivo = visitanteAtualizado.Motivo;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var visitante = await _context.Visitantes.FindAsync(id);
            if (visitante == null)
                return NotFound();

            _context.Visitantes.Remove(visitante);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
