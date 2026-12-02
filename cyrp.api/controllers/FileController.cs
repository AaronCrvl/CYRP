using Microsoft.AspNetCore.Mvc;
using Cyrp.Core.Interfaces;
using Cyrp.Core.Models;
using Cyrp.Core.Schemas;

namespace Cyrp.Api.Controllers
{
    [Route("files")]
    [ApiController]
    public sealed class FileController : ControllerBase
    {
        private const long MaxFileSize = 25 * 1024 * 1024;
        private readonly IAudioAnalysisService _openAIService;

        public FileController(IAudioAnalysisService openAISerivce)
        {
            this._openAIService = openAISerivce;
        }

        [HttpPost("uploadfile")]
        [RequestSizeLimit(MaxFileSize)]
        public async Task<ActionResult<AudioAnalysis>> UploadFile(
            [FromForm] IFormFile[]? files,
            CancellationToken cancellationToken
        )
        {
            if (files == null || files.Length == 0)
                return BadRequest("No files were added to request");

            var audioFiles = files
                .Select(f => new AudioFile(f.FileName, f.ContentType, f.Length, f.OpenReadStream))
                .ToArray();

            var transcription = await _openAIService.TranscribeAsync(audioFiles, cancellationToken);
            var analysis = await _openAIService.AskingForDirections(transcription, cancellationToken);
            return Ok(analysis);
        }
    }
}