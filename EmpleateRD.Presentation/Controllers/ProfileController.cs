using System.Security.Claims;
using EmpleateRD.Application.Dtos.Candidate;
using EmpleateRD.Application.Dtos.Company;
using EmpleateRD.Application.Services.Abstraction;
using EmpleateRD.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmpleateRD.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfileController : ControllerBase
    {
        private readonly ICandidateService _candidateService;
        private readonly ICompanyService _companyService;

        public ProfileController(
            ICandidateService candidateService,
            ICompanyService companyService)
        {
            _candidateService = candidateService;
            _companyService = companyService;
        }

        [HttpPost("candidate")]
        [Authorize(Roles = "Candidate")]
        public async Task<IActionResult> CreateCandidateProfile(
            [FromBody] CreateCandidateProfileDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var existing = await _candidateService.GetProfileAsync(userId);
            if (existing != null)
                return Conflict(new { message = "El perfil ya existe." });

            await _candidateService.CreateProfileAsync(dto, userId);
            return CreatedAtAction(nameof(GetCandidateProfile), null);
        }

        [HttpPost("company")]
        [Authorize(Roles = "Company")]
        public async Task<IActionResult> CreateCompanyProfile(
            [FromBody] CreateCompanyProfileDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var existing = await _companyService.GetProfileAsync(userId);
            if (existing != null)
                return Conflict(new { message = "El perfil ya existe." });

            await _companyService.CreateProfileAsync(dto, userId);
            return CreatedAtAction(nameof(GetCompanyProfile), null);
        }


        [HttpGet("candidate")]
        [Authorize(Roles = "Candidate")]
        public async Task<ActionResult<CandidateProfileDto>> GetCandidateProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var profile = await _candidateService.GetProfileAsync(userId);
            if (profile == null) return NotFound();

            return Ok(profile);
        }

        [HttpGet("company")]
        [Authorize(Roles = "Company")]
        public async Task<ActionResult<CompanyProfileDto>> GetCompanyProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var profile = await _companyService.GetProfileAsync(userId);
            if (profile == null) return NotFound();

            return Ok(profile);
        }


        [HttpPut("candidate")]
        [Authorize(Roles = "Candidate")]
        public async Task<IActionResult> UpdateCandidateProfile(
            [FromBody] UpdateCandidateProfileDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            await _candidateService.UpdateProfileAsync(dto, userId);
            return NoContent();
        }

        [HttpPut("company")]
        [Authorize(Roles = "Company")]
        public async Task<IActionResult> UpdateCompanyProfile(
            [FromBody] UpdateCompanyProfileDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            await _companyService.UpdateProfileAsync(dto, userId);
            return NoContent();
        }


        [HttpGet("company/job/{jobId:int}/postulations")]
        [Authorize(Roles = "Company")]
        public async Task<IActionResult> GetPostulationsByJob(int jobId)
        {
            var postulations = await _companyService.GetPostulationsByJobAsync(jobId);
            return Ok(postulations);
        }

        [HttpPatch("company/postulation/{postulationId:int}")]
        [Authorize(Roles = "Company")]
        public async Task<IActionResult> UpdatePostulation(
            int postulationId,
            [FromBody] Postulation updatedPostulation)
        {
            await _companyService.UpdatePostulationAsync(updatedPostulation);
            return NoContent();
        }
    }
}
