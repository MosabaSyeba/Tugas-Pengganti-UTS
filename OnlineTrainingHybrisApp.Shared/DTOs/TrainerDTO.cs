using System.ComponentModel.DataAnnotations;

namespace OnlineTrainingHybrisApp.Shared.DTOs
{
    // DTO untuk menampilkan data Trainer (list atau detail Trainer). 
    // Output dari API (READ operation).
    public class TrainerDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nama Trainer wajib diisi.")]
        public string Name { get; set; } = string.Empty;

        public string Certification { get; set; } = string.Empty;

        [Range(1, 50, ErrorMessage = "Pengalaman harus antara 1-50 tahun.")]
        public int ExperienceYears { get; set; }

        // Properti yang dihitung (HANYA ADA di DTO)
        // Menunjukkan berapa banyak Course yang diajarkan Trainer ini.
        public int CoursesCount { get; set; }
    }
}
