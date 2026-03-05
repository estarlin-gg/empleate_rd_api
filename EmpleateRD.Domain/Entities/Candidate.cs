
namespace EmpleateRD.Domain.Entities
{
    public class Candidate
    {
        public int Id { get; set; }

        public string UserId { get; set; } = null!;
        public ApplicationUser User { get; set; } = null!;

        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;

        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Education { get; set; }
        public string? Experience { get; set; }
        public string? Skills { get; set; }
        public string? Languages { get; set; }
        public string? Summary { get; set; }
        public string? Achievements { get; set; }
        public string? Availability { get; set; }
        public string? SocialLinks { get; set; }
        public string? ReferencesInfo { get; set; }
        public string? Photo { get; set; }
        public string? CvFile { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Postulation> Applications { get; set; } = new List<Postulation>();
    }


}