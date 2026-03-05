using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmpleateRD.Application.Dtos.Postulation
{
    public class PostulationDto
    {
        public int Id { get; set; }
        public int JobId { get; set; }
        public int CandidateId { get; set; }
        public string CandidateName { get; set; } = null!;
        public string JobTitle { get; set; } = null!;
        public string Status { get; set; } = null!;
        public string? CoverLetter { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
