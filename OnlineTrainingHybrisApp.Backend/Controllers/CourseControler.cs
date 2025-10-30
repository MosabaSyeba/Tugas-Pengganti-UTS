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
    public class CoursesController : ControllerBase
    {
        private readonly TrainingDbContext _context;
        private readonly IMapper _mapper; // Injeksi AutoMapper

        // Constructor Injection
        public CoursesController(TrainingDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // 1. GET ALL: Mengembalikan daftar CourseDto
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CourseDto>>> GetCourses()
        {
            var courses = await _context.Courses
                .Include(c => c.Trainer) // Wajib di-Include untuk mapping TrainerName
                .ToListAsync();

            // Mapping dari List<Course> ke List<CourseDto>
            return Ok(_mapper.Map<IEnumerable<CourseDto>>(courses));
        }

        // **BARU: GET TRAINER LIST FOR DROPDOWN**
        // Endpoint ringan untuk CourseForm mengambil daftar Trainer
        [HttpGet("trainers")]
        public async Task<ActionResult<IEnumerable<TrainerDto>>> GetTrainersList()
        {
            // Cukup ambil Id dan Name, tidak perlu relasi Courses
            var trainers = await _context.Trainers
                .Select(t => new TrainerDto { Id = t.Id, Name = t.Name })
                .ToListAsync();

            return Ok(trainers);
        }
        // **AKHIR BARU**

        // 2. GET BY ID: Mengembalikan CourseDto tunggal
        [HttpGet("{id}")]
        public async Task<ActionResult<CourseDto>> GetCourse(int id)
        {
            var course = await _context.Courses
                .Include(c => c.Trainer)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null)
            {
                return NotFound();
            }

            // Mapping dari Course ke CourseDto
            return _mapper.Map<CourseDto>(course);
        }

        // 3. PUT (UPDATE): Menerima CourseCreateUpdateDto
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCourse(int id, CourseCreateUpdateDto courseDto)
        {
            if (id != courseDto.Id)
            {
                return BadRequest();
            }

            // Mapping DTO ke Model
            var course = _mapper.Map<Course>(courseDto);

            _context.Entry(course).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CourseExists(id))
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

        // 4. POST (CREATE): Menerima CourseCreateUpdateDto
        [HttpPost]
        public async Task<ActionResult<CourseDto>> PostCourse(CourseCreateUpdateDto courseDto)
        {
            // Mapping DTO ke Model
            var course = _mapper.Map<Course>(courseDto);

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            // Ambil Model lengkap (termasuk Trainer) untuk mapping akhir
            await _context.Entry(course).Reference(c => c.Trainer).LoadAsync();

            // Mapping Model ke CourseDto untuk dikirim sebagai response
            var courseDtoResult = _mapper.Map<CourseDto>(course);

            // Perbaikan Krusial: Ganti CreatedAtAction menjadi Ok()
            return Ok(courseDtoResult);
        }

        // 5. DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return NotFound();
            }

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CourseExists(int id)
        {
            return _context.Courses.Any(e => e.Id == id);
        }
    }
}
