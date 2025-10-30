using OnlineTrainingHybrisApp.Shared.DTOs;

namespace OnlineTrainingHybrisApp.Shared.Services
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerDto>> GetTrainersAsync();
        Task<TrainerDto?> GetTrainerByIdAsync(int id);
        Task<bool> CreateTrainerAsync(TrainerCreateUpdateDto trainerDto);
        // KOREKSI UTAMA: Memastikan ada Id dan DTO
        Task<bool> UpdateTrainerAsync(int id, TrainerCreateUpdateDto trainerDto);
        Task<bool> DeleteTrainerAsync(int id);
    }
}
