using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace API_CONEXION_PAYPAD.Models
{
    public class PAYPADConnection
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public int GrupoId { get; set; }
        
        // Propiedad de navegación (opcional para operaciones de escritura)
        public PAYPADGroup? Grupo { get; set; }
        
        [Required]
        [StringLength(100)]
        public string NombreMaquina { get; set; }
        
        [StringLength(50)]
        public string? TeamViewerId { get; set; }
        
        [StringLength(50)]
        public string? TeamViewerPassword { get; set; }
        
        [StringLength(50)]
        public string? AnyDeskId { get; set; }
        
        [StringLength(50)]
        public string? AnyDeskPassword { get; set; }
        
        [StringLength(50)]
        public string? RustDeskId { get; set; }
        
        [StringLength(50)]
        public string? RustDeskPassword { get; set; }
        
        [StringLength(20)]
        public string? IP { get; set; }
        
        [StringLength(100)]
        public string? ClaveEscritorioRemoto { get; set; }
        
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        
        public DateTime? FechaActualizacion { get; set; }
    }
}