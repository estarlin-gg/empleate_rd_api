using EmpleateRD.Domain.Enums;

namespace EmpleateRD.Application.Dtos.Job
{
    public class JobDto
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int CompanyName { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Requirements { get; set; } = null!;
        public string? Location { get; set; }
        public string? JobType { get; set; }
        public string? Salary { get; set; }
        public JobStatus Status { get; set; }
    }
}
