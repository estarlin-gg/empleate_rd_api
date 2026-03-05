namespace EmpleateRD.Application.Dtos.Candidate
{
    public class CreateCandidateProfileDto
    {
        //public string UserId { get; set; } = null!;

        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;

        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }

        public string? Education { get; set; }
        public string? Experience { get; set; }
        public string? Summary { get; set; }

        public List<string>? Skills { get; set; }
        public List<string>? Languages { get; set; }

        public string? Availability { get; set; }
        public string? SocialLinks { get; set; }
    }

}
