using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_CONEXION_PAYPAD.Data;
using API_CONEXION_PAYPAD.Models;

namespace API_CONEXION_PAYPAD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PAYPADGroupsController : ControllerBase
    {
        private readonly PAYPADContext _context;

        public PAYPADGroupsController(PAYPADContext context)
        {
            _context = context;
        }

        // GET: api/PAYPADGroups
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PAYPADGroup>>> GetGrupos()
        {
            return await _context.Grupos
                .Include(g => g.Conexiones)
                .ToListAsync();
        }

        // GET: api/PAYPADGroups/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PAYPADGroup>> GetPAYPADGroup(int id)
        {
            var pAYPADGroup = await _context.Grupos
                .Include(g => g.Conexiones)
                .FirstOrDefaultAsync(g => g.Id == id);

            if (pAYPADGroup == null)
            {
                return NotFound();
            }

            return pAYPADGroup;
        }

        // PUT: api/PAYPADGroups/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPAYPADGroup(int id, PAYPADGroup pAYPADGroup)
        {
            if (id != pAYPADGroup.Id)
            {
                return BadRequest();
            }

            // Desasociar cualquier entidad previamente rastreada con el mismo ID
            var local = _context.Set<PAYPADGroup>()
                .Local
                .FirstOrDefault(entry => entry.Id.Equals(pAYPADGroup.Id));
                
            if (local != null)
            {
                _context.Entry(local).State = EntityState.Detached;
            }

            _context.Entry(pAYPADGroup).State = EntityState.Modified;
            pAYPADGroup.FechaActualizacion = DateTime.Now;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PAYPADGroupExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/PAYPADGroups
        [HttpPost]
        public async Task<ActionResult<PAYPADGroup>> PostPAYPADGroup(PAYPADGroup pAYPADGroup)
        {
            pAYPADGroup.FechaCreacion = DateTime.Now;
            _context.Grupos.Add(pAYPADGroup);
            await _context.SaveChangesAsync();

            // Recuperar el grupo creado con sus conexiones para la respuesta
            var createdGroup = await _context.Grupos
                .Include(g => g.Conexiones)
                .FirstOrDefaultAsync(g => g.Id == pAYPADGroup.Id);

            return CreatedAtAction("GetPAYPADGroup", new { id = createdGroup.Id }, createdGroup);
        }

        // DELETE: api/PAYPADGroups/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePAYPADGroup(int id)
        {
            var pAYPADGroup = await _context.Grupos
                .Include(g => g.Conexiones)
                .FirstOrDefaultAsync(g => g.Id == id);
                
            if (pAYPADGroup == null)
            {
                return NotFound();
            }

            // Eliminar también todas las conexiones asociadas
            _context.Conexiones.RemoveRange(pAYPADGroup.Conexiones);
            _context.Grupos.Remove(pAYPADGroup);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool PAYPADGroupExists(int id)
        {
            return _context.Grupos.Any(e => e.Id == id);
        }
    }
}