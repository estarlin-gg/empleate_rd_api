using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmpleateRD.Application.Dtos.Postulation
{
    public class UpdatePostulationDto
    {
        public int Id { get; set; }
        public string? CoverLetter { get; set; }
        public string? Status { get; set; } 
    }
}
