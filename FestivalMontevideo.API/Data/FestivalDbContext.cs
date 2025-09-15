using FestivalMontevideo.API.Models;
using Microsoft.EntityFrameworkCore;

namespace FestivalMontevideo.API.Data
{
    public class FestivalDbContext : DbContext
    {
        public FestivalDbContext(DbContextOptions<FestivalDbContext> options) : base(options)
        {
        }

        public DbSet<Director> Directors { get; set; }
        public DbSet<Movie> Movies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Director>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Nationality).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Biography).HasMaxLength(1000);
                entity.Property(e => e.ExperienceLevel).IsRequired().HasMaxLength(20);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("datetime('now')");
            });

            modelBuilder.Entity<Movie>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Synopsis).IsRequired().HasMaxLength(2000);
                entity.Property(e => e.Category).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Country).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Language).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Status).IsRequired().HasMaxLength(20);
                entity.Property(e => e.RegistrationDate).HasDefaultValueSql("datetime('now')");

                entity.HasOne(d => d.Director)
                      .WithMany(p => p.Movies)
                      .HasForeignKey(d => d.DirectorId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Director>().HasData(
                new Director
                {
                    Id = 1,
                    Name = "Carlos",
                    LastName = "García",
                    BirthDate = new DateTime(1975, 3, 15),
                    Nationality = "Uruguayo",
                    Biography = "Director uruguayo con más de 20 años de experiencia en cine independiente.",
                    ExperienceLevel = "Expert",
                    CreatedAt = DateTime.UtcNow
                },
                new Director
                {
                    Id = 2,
                    Name = "María",
                    LastName = "Rodríguez",
                    BirthDate = new DateTime(1985, 7, 22),
                    Nationality = "Argentina",
                    Biography = "Directora emergente especializada en documentales sociales.",
                    ExperienceLevel = "Intermediate",
                    CreatedAt = DateTime.UtcNow
                },
                new Director
                {
                    Id = 3,
                    Name = "Diego",
                    LastName = "Silva",
                    BirthDate = new DateTime(1990, 11, 8),
                    Nationality = "Brasileño",
                    Biography = "Primer largometraje. Graduado de la Escuela de Cine de São Paulo.",
                    ExperienceLevel = "Beginner",
                    CreatedAt = DateTime.UtcNow
                }
            );

            modelBuilder.Entity<Movie>().HasData(
                new Movie
                {
                    Id = 1,
                    Title = "Memorias del Río",
                    Year = 2024,
                    Duration = 95,
                    Synopsis = "Una historia íntima sobre la relación entre un pescador y su nieto en las costas del Río de la Plata.",
                    Category = "Ficción",
                    DirectorId = 1,
                    Country = "Uruguay",
                    Language = "Español",
                    IsFirstWork = false,
                    RegistrationDate = DateTime.UtcNow,
                    Status = "Registered"
                },
                new Movie
                {
                    Id = 2,
                    Title = "Voces de la Tierra",
                    Year = 2024,
                    Duration = 78,
                    Synopsis = "Documental que explora las luchas de las comunidades rurales por la preservación de sus tierras.",
                    Category = "Documental",
                    DirectorId = 2,
                    Country = "Argentina",
                    Language = "Español",
                    IsFirstWork = false,
                    RegistrationDate = DateTime.UtcNow,
                    Status = "Registered"
                },
                new Movie
                {
                    Id = 3,
                    Title = "Primer Día",
                    Year = 2024,
                    Duration = 25,
                    Synopsis = "Cortometraje que narra el primer día de clases de un niño en una escuela rural.",
                    Category = "Cortometraje",
                    DirectorId = 3,
                    Country = "Brasil",
                    Language = "Portugués",
                    IsFirstWork = true,
                    RegistrationDate = DateTime.UtcNow,
                    Status = "Registered"
                }
            );
        }
    }
}
