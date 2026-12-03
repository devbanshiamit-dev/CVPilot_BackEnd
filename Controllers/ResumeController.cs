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
            var UserId = int.Parse(User.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value ?? "0");

            var analysisResult = 
                await _resumeServices.AnalysisFileAsync(UserId, resumeId);

            return Ok(analysisResult);
        }
        [HttpPost("upload")]
        [EnableRateLimiting("FixedPolicy")]
        public async Task<IActionResult> UploadResume(IFormFile file)
        {
            var resumeId = await _resumeServices.UploadResumeAsync(file);
            return Ok(new { ResumeId = resumeId });
        }
        [HttpGet("download")]
        [EnableRateLimiting("FixedPolicy")]
        public async Task<IActionResult> DownloadResume(int resumeId)
        {
            var resume = await _resumeServices.DownloadResumeAsync(resumeId);
            return Ok(resume);
        }
    }
}
