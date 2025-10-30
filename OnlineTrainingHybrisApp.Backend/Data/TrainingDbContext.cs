using Microsoft.EntityFrameworkCore;
using OnlineTrainingHybrisApp.Shared.Models; // Wajib referensi ke Shared!

namespace OnlineTrainingHybrisApp.Backend.Data
{
    public class TrainingDbContext : DbContext
    {
        // Constructor wajib untuk Dependency Injection
        public TrainingDbContext(DbContextOptions<TrainingDbContext> options) : base(options) { }

        // DbSet untuk Entitas (Tabel)
        public DbSet<Course> Courses { get; set; } = default!;
        public DbSet<Trainer> Trainers { get; set; } = default!;

        // Konfigurasi relasi, seeding data, dll.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Tambahkan data awal (Seed Data) agar API tidak kosong saat dijalankan
            modelBuilder.Entity<Trainer>().HasData(
                new Trainer { Id = 1, Name = "Mr. John Smith", Certification = "CELTA", ExperienceYears = 5 },
                new Trainer { Id = 2, Name = "Ms. Anya Taylor", Certification = "TEFL", ExperienceYears = 3 }
            );

            modelBuilder.Entity<Course>().HasData(
                new Course
                {
                    Id = 1,
                    Title = "IELTS Preparation",
                    Level = "C1",
                    Price = 2500000,
                    TotalModules = 12,
                    TrainerId = 1,
                    // **TAMBAHKAN INI**
                    Description = "Kursus intensif untuk persiapan ujian IELTS."
                },
                new Course
                {
                    Id = 2,
                    Title = "Basic English Grammar",
                    Level = "A1",
                    Price = 500000,
                    TotalModules = 8,
                    TrainerId = 2,
                    // **TAMBAHKAN INI**
                    Description = "Mempelajari dasar-dasar tata bahasa Inggris."
                }
            );
        }
    }
}