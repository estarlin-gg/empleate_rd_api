using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmpleateRD.Application.Dtos.Job
{
    public class CreateJobDto
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Requirements { get; set; } = null!;
        public string? Location { get; set; }
        public string? JobType { get; set; }
        public string? Salary { get; set; }
    }
}
