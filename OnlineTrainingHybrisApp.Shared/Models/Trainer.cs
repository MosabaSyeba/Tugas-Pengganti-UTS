using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineTrainingHybrisApp.Shared.Models
{
    public class Trainer
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Certification { get; set; }
        public int ExperienceYears { get; set; }
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
