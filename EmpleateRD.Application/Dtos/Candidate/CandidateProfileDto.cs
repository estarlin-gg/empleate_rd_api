namespace EmpleateRD.Application.Dtos.Candidate
{
    public class CandidateProfileDto
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;

        public string? Phone { get; set; }
        public string? City { get; set; }

        public string? Education { get; set; }
        public string? Experience { get; set; }
        public string? Summary { get; set; }

        public List<string>? Skills { get; set; }
        public List<string>? Languages { get; set; }

        public string? Availability { get; set; }
    }

}
