using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineTrainingHybrisApp.Backend.Data;
using OnlineTrainingHybrisApp.Shared.DTOs;
using OnlineTrainingHybrisApp.Shared.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OnlineTrainingHybrisApp.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TrainersController : ControllerBase
    {
        private readonly TrainingDbContext _context;
        private readonly IMapper _mapper; // Injeksi AutoMapper

        // Constructor Injection
        public TrainersController(TrainingDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // 1. GET ALL: Mengembalikan daftar TrainerDto
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TrainerDto>>> GetTrainers()
        {
            var trainers = await _context.Trainers
                .Include(t => t.Courses) // Wajib di-Include untuk menghitung CoursesCount
                .ToListAsync();

            // Mapping dari List<Trainer> ke List<TrainerDto>
            return Ok(_mapper.Map<IEnumerable<TrainerDto>>(trainers));
        }

        // 2. GET BY ID: Mengembalikan TrainerDto tunggal
        [HttpGet("{id}")]
        public async Task<ActionResult<TrainerDto>> GetTrainer(int id)
        {
            var trainer = await _context.Trainers
                .Include(t => t.Courses)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (trainer == null)
            {
                return NotFound();
            }

            // Mapping dari Trainer ke TrainerDto
            return _mapper.Map<TrainerDto>(trainer);
        }

        // 3. PUT (UPDATE): Menerima TrainerCreateUpdateDto
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTrainer(int id, TrainerCreateUpdateDto trainerDto)
        {
            if (id != trainerDto.Id)
            {
                return BadRequest();
            }

            // Mapping DTO ke Model
            var trainer = _mapper.Map<Trainer>(trainerDto);

            _context.Entry(trainer).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TrainerExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // 4. POST (CREATE): Menerima TrainerCreateUpdateDto
        [HttpPost]
        public async Task<ActionResult<TrainerDto>> PostTrainer(TrainerCreateUpdateDto trainerDto)
        {
            // Mapping DTO ke Model
            var trainer = _mapper.Map<Trainer>(trainerDto);

            _context.Trainers.Add(trainer);
            await _context.SaveChangesAsync();

            // Mapping Model ke TrainerDto untuk dikirim sebagai response
            var trainerDtoResult = _mapper.Map<TrainerDto>(trainer);

            // Mengembalikan Ok (200) yang lebih mudah ditangani oleh Blazor
            return Ok(trainerDtoResult);
        }

        // 5. DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTrainer(int id)
        {
            var trainer = await _context.Trainers.FindAsync(id);
            if (trainer == null)
            {
                return NotFound();
            }

            // Hapus semua Course yang terikat ke Trainer ini (Cascade Delete)
            // Ini penting karena In-Memory DB tidak otomatis menjalankan Cascade Delete
            var courses = _context.Courses.Where(c => c.TrainerId == id);
            _context.Courses.RemoveRange(courses);

            _context.Trainers.Remove(trainer);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TrainerExists(int id)
        {
            return _context.Trainers.Any(e => e.Id == id);
        }
    }
}
