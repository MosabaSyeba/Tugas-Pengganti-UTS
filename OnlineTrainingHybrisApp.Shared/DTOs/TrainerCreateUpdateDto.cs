using System.ComponentModel.DataAnnotations;

namespace OnlineTrainingHybrisApp.Shared.DTOs
{
    // DTO untuk menerima data dari Form Tambah/Edit Trainer. 
    // Input ke API (CREATE/UPDATE operation).
    public class TrainerCreateUpdateDto
    {
        // ID diperlukan saat mengedit (PUT), tapi bisa 0 saat membuat (POST)
        public int Id { get; set; }

        [Required(ErrorMessage = "Nama Trainer wajib diisi.")]
        public string Name { get; set; } = string.Empty;

        public string Certification { get; set; } = string.Empty;

        [Range(1, 50, ErrorMessage = "Pengalaman harus antara 1-50 tahun.")]
        public int ExperienceYears { get; set; }
    }
}
