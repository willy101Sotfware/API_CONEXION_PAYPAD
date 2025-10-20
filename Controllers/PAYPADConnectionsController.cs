using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_CONEXION_PAYPAD.Data;
using API_CONEXION_PAYPAD.Models;

namespace API_CONEXION_PAYPAD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PAYPADConnectionsController : ControllerBase
    {
        private readonly PAYPADContext _context;

        public PAYPADConnectionsController(PAYPADContext context)
        {
            _context = context;
        }

        // GET: api/PAYPADConnections
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PAYPADConnection>>> GetConexiones()
        {
            return await _context.Conexiones
                .Include(c => c.Grupo)
                .ToListAsync();
        }

        // GET: api/PAYPADConnections/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PAYPADConnection>> GetPAYPADConnection(int id)
        {
            var pAYPADConnection = await _context.Conexiones
                .Include(c => c.Grupo)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (pAYPADConnection == null)
            {
                return NotFound();
            }

            return pAYPADConnection;
        }

        // GET: api/PAYPADConnections/ByGroup/5
        [HttpGet("ByGroup/{groupId}")]
        public async Task<ActionResult<IEnumerable<PAYPADConnection>>> GetConexionesByGroup(int groupId)
        {
            return await _context.Conexiones
                .Where(c => c.GrupoId == groupId)
                .Include(c => c.Grupo)
                .ToListAsync();
        }

        // PUT: api/PAYPADConnections/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPAYPADConnection(int id, PAYPADConnection pAYPADConnection)
        {
            if (id != pAYPADConnection.Id)
            {
                return BadRequest();
            }

            // Validar que el grupo exista
            var grupo = await _context.Grupos.FindAsync(pAYPADConnection.GrupoId);
            if (grupo == null)
            {
                return BadRequest("El grupo especificado no existe.");
            }

            // Desasociar cualquier entidad previamente rastreada con el mismo ID
            var local = _context.Set<PAYPADConnection>()
                .Local
                .FirstOrDefault(entry => entry.Id.Equals(pAYPADConnection.Id));
                
            if (local != null)
            {
                _context.Entry(local).State = EntityState.Detached;
            }

            // No incluir el objeto Grupo en el rastreo
            _context.Entry(pAYPADConnection).State = EntityState.Modified;
            pAYPADConnection.FechaActualizacion = DateTime.Now;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PAYPADConnectionExists(id))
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

        // POST: api/PAYPADConnections
        [HttpPost]
        public async Task<ActionResult<PAYPADConnection>> PostPAYPADConnection(PAYPADConnection pAYPADConnection)
        {
            // Validar que el grupo exista
            var grupo = await _context.Grupos.FindAsync(pAYPADConnection.GrupoId);
            if (grupo == null)
            {
                return BadRequest("El grupo especificado no existe.");
            }

            pAYPADConnection.FechaCreacion = DateTime.Now;
            // No incluir el objeto Grupo en el rastreo
            pAYPADConnection.Grupo = null;
            
            _context.Conexiones.Add(pAYPADConnection);
            await _context.SaveChangesAsync();

            // Recuperar la conexión con el grupo para la respuesta
            var createdConnection = await _context.Conexiones
                .Include(c => c.Grupo)
                .FirstOrDefaultAsync(c => c.Id == pAYPADConnection.Id);

            return CreatedAtAction("GetPAYPADConnection", new { id = createdConnection.Id }, createdConnection);
        }

        // DELETE: api/PAYPADConnections/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePAYPADConnection(int id)
        {
            var pAYPADConnection = await _context.Conexiones.FindAsync(id);
            if (pAYPADConnection == null)
            {
                return NotFound();
            }

            _context.Conexiones.Remove(pAYPADConnection);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool PAYPADConnectionExists(int id)
        {
            return _context.Conexiones.Any(e => e.Id == id);
        }
    }
}