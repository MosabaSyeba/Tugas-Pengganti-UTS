using System.ComponentModel.DataAnnotations;

namespace OnlineTrainingHybrisApp.Shared.DTOs
{
    // DTO untuk menerima data dari Form Tambah/Edit Course (digunakan di CourseForm.razor)
    public class CourseCreateUpdateDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Judul wajib diisi.")]
        [StringLength(100, ErrorMessage = "Judul terlalu panjang.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Level wajib diisi.")]
        public string Level { get; set; } = string.Empty;

        [Range(0, double.MaxValue, ErrorMessage = "Harga tidak valid.")]
        public double Price { get; set; }

        public int TotalModules { get; set; }

        public string? Description { get; set; }

        [Required(ErrorMessage = "Trainer wajib dipilih.")]
        public int TrainerId { get; set; }
    }

}
