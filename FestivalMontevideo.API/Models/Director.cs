using System.ComponentModel.DataAnnotations;

namespace FestivalMontevideo.API.Models
{
    public class Director
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;
        
        public DateTime BirthDate { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Nationality { get; set; } = string.Empty;
        
        [StringLength(1000)]
        public string? Biography { get; set; }
        
        [Required]
        [StringLength(20)]
        public string ExperienceLevel { get; set; } = string.Empty; // "Beginner", "Intermediate", "Expert"
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public virtual ICollection<Movie> Movies { get; set; } = new List<Movie>();
    }
}
