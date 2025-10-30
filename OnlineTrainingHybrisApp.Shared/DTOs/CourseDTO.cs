using System.ComponentModel.DataAnnotations;

namespace OnlineTrainingHybrisApp.Shared.DTOs
{
    // DTO untuk menampilkan data Course di list/detail
    public class CourseDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nama Course wajib diisi.")]
        [StringLength(100, ErrorMessage = "Nama terlalu panjang.")]
        public string Name { get; set; } = string.Empty;

        [Range(1, 1000, ErrorMessage = "Durasi harus antara 1 sampai 1000 jam.")]
        public int DurationHours { get; set; }

        [Required(ErrorMessage = "Kategori wajib diisi.")]
        public string Category { get; set; } = string.Empty;

        // Properti Trainer hanya untuk ditampilkan (READ-ONLY)
        public int TrainerId { get; set; }

        // Properti kompleks untuk menampilkan Nama Trainer
        public string TrainerName { get; set; } = string.Empty;
    }
}