using System.Collections.Generic;
using System.Threading.Tasks;
using OnlineTrainingHybrisApp.Shared.DTOs; // Menggunakan DTOs

namespace OnlineTrainingHybrisApp.Shared.Services
{
    // Interface untuk CourseService
    public interface ICourseService
    {
        // CRUD untuk Course
        // Mengatasi Nullability Warning: return Enumerable.Empty<CourseDto>() di implementasi.
        Task<IEnumerable<CourseDto>> GetCoursesAsync();
        Task<CourseDto?> GetCourseByIdAsync(int id);

        // KOREKSI UTAMA: Mengembalikan Task<bool> untuk konsistensi.
        Task<bool> CreateCourseAsync(CourseCreateUpdateDto newCourseDto);

        // KOREKSI UTAMA: Memastikan metode update menerima ID
        Task<bool> UpdateCourseAsync(int id, CourseCreateUpdateDto updatedCourseDto);

        Task<bool> DeleteCourseAsync(int id);

        // Metode Helper (sudah dihapus dari implementasi sebelumnya, tapi jika Anda perlukan)
        // Jika Anda masih ingin menggunakan metode ini, Anda harus membuatnya di implementasi.
        // Task<IEnumerable<TrainerDto>?> GetTrainersForDropdownAsync(); 
    }
}