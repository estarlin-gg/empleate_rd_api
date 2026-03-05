using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmpleateRD.Domain.Enums;

namespace EmpleateRD.Application.Dtos.Job
{
    public class UpdateJobDto
    {
        public int Id { get; set; } 
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Requirements { get; set; }
        public string? Location { get; set; }
        public string? JobType { get; set; }
        public string? Salary { get; set; }
        public JobStatus? Status { get; set; }
    }
}
