using AutoMapper;
using OnlineTrainingHybrisApp.Shared.DTOs;
using OnlineTrainingHybrisApp.Shared.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OnlineTrainingHybrisApp.Backend.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // --- COURSE MAPPINGS ---

            // 1. Course (Model DB) -> CourseDto (tampilan di Blazor)
            CreateMap<Course, CourseDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Level))
                .ForMember(dest => dest.DurationHours, opt => opt.MapFrom(src => src.TotalModules))
                .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.Trainer.Name));

            // 2. CourseCreateUpdateDto (input form Blazor) -> Course (Model DB)
            CreateMap<CourseCreateUpdateDto, Course>()
                // Abaikan Id saat Create (Id akan di-generate oleh DB)
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
                .ForMember(dest => dest.Level, opt => opt.MapFrom(src => src.Level))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price))
                .ForMember(dest => dest.TotalModules, opt => opt.MapFrom(src => src.TotalModules))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.TrainerId, opt => opt.MapFrom(src => src.TrainerId));


            // --- TRAINER MAPPINGS ---

            // 3. Trainer (Model DB) -> TrainerDto (tampilan di Blazor)
            CreateMap<Trainer, TrainerDto>()
                .ForMember(dest => dest.CoursesCount,
                           opt => opt.MapFrom(src => src.Courses.Count));

            // 4. TrainerCreateUpdateDto (input form Blazor) -> Trainer (Model DB)
            CreateMap<TrainerCreateUpdateDto, Trainer>();
        }
    }
}
