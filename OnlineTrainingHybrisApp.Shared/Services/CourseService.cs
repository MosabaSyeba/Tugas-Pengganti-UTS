using System.Net.Http.Json;
using OnlineTrainingHybrisApp.Shared.DTOs;
using System.Net;
using System.Net.Http;

namespace OnlineTrainingHybrisApp.Shared.Services
{
    // Menggunakan Primary Constructor untuk inject HttpClient
    public class CourseService(HttpClient httpClient) : ICourseService
    {
        private readonly HttpClient _httpClient = httpClient;
        private const string ApiUrl = "api/Courses";

        // Mengambil semua Course
        public async Task<IEnumerable<CourseDto>> GetCoursesAsync()
        {
            try
            {
                // Mengambil List CourseDto
                var courses = await _httpClient.GetFromJsonAsync<List<CourseDto>>(ApiUrl);

                // Mengatasi Nullability: memastikan return bukan null
                return courses ?? Enumerable.Empty<CourseDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching courses: {ex.Message}");
                // Mengatasi Nullability: return list kosong jika gagal
                return Enumerable.Empty<CourseDto>();
            }
        }

        // Mengambil Course berdasarkan ID
        public async Task<CourseDto?> GetCourseByIdAsync(int id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<CourseDto>($"{ApiUrl}/{id}");
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                Console.WriteLine($"Course with ID {id} not found.");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching course: {ex.Message}");
                return null;
            }
        }

        // Membuat Course baru (menggunakan DTO)
        public async Task<bool> CreateCourseAsync(CourseCreateUpdateDto courseDto)
        {
            try
            {
                // Mengirim CourseCreateUpdateDto
                var response = await _httpClient.PostAsJsonAsync(ApiUrl, courseDto);

                // Return Task<bool>
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating course: {ex.Message}");
                return false;
            }
        }

        // Memperbarui Course (menggunakan Id dan DTO)
        // KOREKSI: Signature metode sekarang cocok dengan Interface (Id dan DTO)
        public async Task<bool> UpdateCourseAsync(int id, CourseCreateUpdateDto courseDto)
        {
            try
            {
                // Mengirim CourseCreateUpdateDto
                var response = await _httpClient.PutAsJsonAsync($"{ApiUrl}/{id}", courseDto);

                // Return Task<bool>
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating course: {ex.Message}");
                return false;
            }
        }

        // Menghapus Course
        public async Task<bool> DeleteCourseAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{ApiUrl}/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting course: {ex.Message}");
                return false;
            }
        }
    }
}
