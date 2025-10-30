using System.Net.Http.Json;
using OnlineTrainingHybrisApp.Shared.DTOs;
using System.Net;

namespace OnlineTrainingHybrisApp.Shared.Services
{
    // Menggunakan Primary Constructor untuk inject HttpClient
    public class TrainerService(HttpClient httpClient) : ITrainerService
    {
        private readonly HttpClient _httpClient = httpClient;
        private const string ApiUrl = "api/Trainers";

        // Mengambil semua Trainer
        public async Task<IEnumerable<TrainerDto>> GetTrainersAsync()
        {
            try
            {
                // Mengambil List TrainerDto
                var trainers = await _httpClient.GetFromJsonAsync<List<TrainerDto>>(ApiUrl);

                // Mengatasi error Nullability: memastikan return bukan null
                return trainers ?? Enumerable.Empty<TrainerDto>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching trainers: {ex.Message}");
                // Mengatasi error Nullability: return list kosong jika gagal
                return Enumerable.Empty<TrainerDto>();
            }
        }

        // Mengambil Trainer berdasarkan ID
        public async Task<TrainerDto?> GetTrainerByIdAsync(int id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<TrainerDto>($"{ApiUrl}/{id}");
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                Console.WriteLine($"Trainer with ID {id} not found.");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching trainer: {ex.Message}");
                return null;
            }
        }

        // Membuat Trainer baru (menggunakan DTO)
        public async Task<bool> CreateTrainerAsync(TrainerCreateUpdateDto trainerDto)
        {
            try
            {
                // Mengirim TrainerCreateUpdateDto
                var response = await _httpClient.PostAsJsonAsync(ApiUrl, trainerDto);

                // Return Task<bool>
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating trainer: {ex.Message}");
                return false;
            }
        }

        // Memperbarui Trainer (menggunakan Id dan DTO)
        // KOREKSI UTAMA: Signature metode sekarang cocok dengan Interface (Id dan DTO)
        public async Task<bool> UpdateTrainerAsync(int id, TrainerCreateUpdateDto trainerDto)
        {
            try
            {
                // Mengirim TrainerCreateUpdateDto
                var response = await _httpClient.PutAsJsonAsync($"{ApiUrl}/{id}", trainerDto);

                // Return Task<bool>
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating trainer: {ex.Message}");
                return false;
            }
        }

        // Menghapus Trainer
        public async Task<bool> DeleteTrainerAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{ApiUrl}/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting trainer: {ex.Message}");
                return false;
            }
        }
    }
}
