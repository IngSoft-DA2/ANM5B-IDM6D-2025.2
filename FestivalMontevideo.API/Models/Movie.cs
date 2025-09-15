using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FestivalMontevideo.API.Models
{
    public class Movie
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        public int Year { get; set; }
        
        [Required]
        public int Duration { get; set; } // in minutes
        
        [Required]
        [StringLength(2000)]
        public string Synopsis { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string Category { get; set; } = string.Empty; // "Ficción", "Documental", "Cortometraje", "Cine Latinoamericano", "Primera Obra"
        
        [Required]
        public int DirectorId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Country { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string Language { get; set; } = string.Empty;
        
        public bool IsFirstWork { get; set; } = false;
        
        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;
        
        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Registered"; // "Registered", "Under Review", "Accepted", "Rejected"
        
        // Navigation property
        [ForeignKey("DirectorId")]
        public virtual Director Director { get; set; } = null!;
    }
}
