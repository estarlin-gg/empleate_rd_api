using EmpleateRD.Domain.Enums;


namespace EmpleateRD.Domain.Entities
{
    public class Job
    {
        public int Id { get; set; }

        public int CompanyId { get; set; }
        public Company Company { get; set; } = null!;

        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Requirements { get; set; } = null!;
        public string? Location { get; set; }
        public string? JobType { get; set; }
        public string? Salary { get; set; }

        public JobStatus Status { get; set; } = JobStatus.Active;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Postulation> Postulation { get; set; } = new List<Postulation>();
    }


}