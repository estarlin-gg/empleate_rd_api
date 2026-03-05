using System.Security.Claims;
using EmpleateRD.Application.Dtos.Postulation;
using EmpleateRD.Application.Services.Abstraction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmpleateRD.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostulationController : ControllerBase
    {
        private readonly IPostulationService _postulationService;

        public PostulationController(IPostulationService postulationService)
        {
            _postulationService = postulationService;
        }


        [HttpPost]
        public async Task<IActionResult> ApplyToJob([FromBody] CreatePostulationDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            await _postulationService.ApplyToJobAsync(dto, userId);

            return Ok(new { message = "Postulation created successfully." });
        }

 
        [HttpPut("{postulationId:int}")]
        public async Task<IActionResult> UpdatePostulation(int postulationId, [FromBody] UpdatePostulationDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            dto.Id = postulationId;
            await _postulationService.UpdatePostulationAsync(dto, userId);

            return NoContent();
        }


        [HttpDelete("{postulationId:int}")]
        public async Task<IActionResult> CancelPostulation(int postulationId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            await _postulationService.CancelPostulationAsync(postulationId, userId);

            return NoContent();
        }


        [HttpGet("mine")]
        public async Task<ActionResult<IEnumerable<PostulationDto>>> GetMyPostulations()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var postulations = await _postulationService.GetPostulationsByCandidateAsync(userId);
            return Ok(postulations);
        }

     
        [HttpGet("job/{jobId:int}")]
        [Authorize(Roles = "Company,Admin")] 
        public async Task<ActionResult<IEnumerable<PostulationDto>>> GetPostulationsByJob(int jobId)
        {
            var postulations = await _postulationService.GetPostulationsByJobAsync(jobId);
            return Ok(postulations);
        }

        [HttpGet("{postulationId:int}")]
        public async Task<ActionResult<PostulationDto>> GetPostulationById(int postulationId)
        {
            var postulation = await _postulationService.GetPostulationByIdAsync(postulationId);
            if (postulation == null) return NotFound();

            return Ok(postulation);
        }

    }
}
