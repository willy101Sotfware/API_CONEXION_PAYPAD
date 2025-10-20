using System.ComponentModel.DataAnnotations;

namespace API_CONEXION_PAYPAD.Models
{
    public class PAYPADGroup
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string NombreGrupo { get; set; }
        
        [StringLength(500)]
        public string? Descripcion { get; set; }
        
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        
        public DateTime? FechaActualizacion { get; set; }
        
        // Relación con las conexiones
        public ICollection<PAYPADConnection> Conexiones { get; set; } = new List<PAYPADConnection>();
    }
}