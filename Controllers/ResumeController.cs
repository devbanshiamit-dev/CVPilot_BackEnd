using CVPilotAPI.ResumeService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CVPilotAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResumeController : ControllerBase
    {
        private readonly IResumeService _resumeServices;

        public ResumeController(IResumeService resumeServices)
        {
            _resumeServices = resumeServices;
        }

        [HttpGet("analyze")]
        [EnableRateLimiting("FixedPolicy")]
        public async Task<IActionResult> AnalyzeResume(int resumeId)
        {
            if (!int.TryParse(User.FindFirst("UserId")?.Value, out var userId))
            {
                return Unauthorized("Invalid or missing UserId claim.");
            }

            var analysisResult =
                await _resumeServices.AnalysisFileAsync(userId, resumeId);

            return Ok(analysisResult);
        }
        [HttpPost("upload")]
        [EnableRateLimiting("FixedPolicy")]
        public async Task<IActionResult> UploadResume(IFormFile file)
        {
            if (!int.TryParse(User.FindFirst("UserId")?.Value, out var userId))
            {
                return Unauthorized("Invalid or missing UserId claim.");
            }

            var resumeId = await _resumeServices.UploadResumeAsync(file, userId);

            return Ok(new { ResumeId = resumeId });
        }
        [HttpGet("download")]
        [EnableRateLimiting("FixedPolicy")]
        public async Task<IActionResult> DownloadResume(int resumeId)
        {
            if (!int.TryParse(User.FindFirst("UserId")?.Value, out var userId))
            {
                return Unauthorized("Invalid or missing UserId claim.");
            }

            var resume = await _resumeServices.DownloadResumeAsync(resumeId, userId);
            return Ok(resume);
        }
    }
}
