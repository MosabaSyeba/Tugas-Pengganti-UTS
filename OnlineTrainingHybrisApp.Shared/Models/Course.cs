using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineTrainingHybrisApp.Shared.Models
{
    public class Course
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required string Level { get; set; }
        public double Price { get; set; }
        public int TotalModules { get; set; }
        public string? Description { get; set; }
        // Foreign Key & Navigation
        public int TrainerId { get; set; }
        public Trainer? Trainer { get; set; }
    }
}
