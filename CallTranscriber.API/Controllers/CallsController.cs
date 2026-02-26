using CallTranscriber.API.DTOs;
using CallTranscriber.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace CallTranscriber.API.Controllers
{
    /// <summary>
    /// Calls and transcription endpoints
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class CallsController : ControllerBase
    {
        private readonly CallTranscriptionService _service;
        private readonly ILogger<CallsController> _logger;

        public CallsController(CallTranscriptionService service, ILogger<CallsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Get all calls
        /// </summary>
        [HttpGet]
        public async Task<ActionResult> GetCalls([FromQuery] string? searchTerm, [FromQuery] string? sentiment)
        {
            var calls = await _service.GetAllCallsAsync(searchTerm, sentiment);
            var dtos = calls.Select(c => new CallDto
            {
                Id = c.Id,
                CallerName = c.CallerName,
                CallerPhone = c.CallerPhone,
                ReceiverPhone = c.ReceiverPhone,
                CreatedAt = c.CreatedAt,
                DurationSeconds = c.DurationSeconds,
                Status = c.Status,
                Transcription = c.Transcriptions.FirstOrDefault() != null ? new TranscriptionDto
                {
                    Id = c.Transcriptions.First().Id,
                    TranscriptText = c.Transcriptions.First().TranscriptText,
                    Sentiment = c.Transcriptions.First().Sentiment,
                    KeyPhrases = c.Transcriptions.First().KeyPhrases,
                    ActionItems = c.Transcriptions.First().ActionItems,
                    ConfidenceScore = c.Transcriptions.First().ConfidenceScore,
                    TranscribedAt = c.Transcriptions.First().TranscribedAt
                } : null
            }).ToList();

            return Ok(dtos);
        }

        /// <summary>
        /// Get a specific call
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult> GetCall(Guid id)
        {
            var call = await _service.GetCallByIdAsync(id);
            if (call is null)
                return NotFound();

            var dto = new CallDto
            {
                Id = call.Id,
                CallerName = call.CallerName,
                CallerPhone = call.CallerPhone,
                ReceiverPhone = call.ReceiverPhone,
                CreatedAt = call.CreatedAt,
                DurationSeconds = call.DurationSeconds,
                Status = call.Status,
                Transcription = call.Transcriptions.FirstOrDefault() != null ? new TranscriptionDto
                {
                    Id = call.Transcriptions.First().Id,
                    TranscriptText = call.Transcriptions.First().TranscriptText,
                    Sentiment = call.Transcriptions.First().Sentiment,
                    KeyPhrases = call.Transcriptions.First().KeyPhrases,
                    ActionItems = call.Transcriptions.First().ActionItems,
                    ConfidenceScore = call.Transcriptions.First().ConfidenceScore,
                    TranscribedAt = call.Transcriptions.First().TranscribedAt
                } : null
            };

            return Ok(dto);
        }

        /// <summary>
        /// Create a call and transcribe it
        /// </summary>
        [HttpPost]
        public async Task<ActionResult> CreateCall([FromBody] CreateCallDto dto)
        {
            var call = await _service.CreateAndTranscribeCallAsync(
                dto.CallerName,
                dto.CallerPhone,
                dto.ReceiverPhone,
                dto.AudioUrl
            );

            return CreatedAtAction(nameof(GetCall), new { id = call.Id }, call);
        }

        /// <summary>
        /// Search transcriptions
        /// </summary>
        [HttpGet("search")]
        public async Task<ActionResult> SearchTranscriptions([FromQuery] string q)
        {
            if (string.IsNullOrWhiteSpace(q))
                return BadRequest("Search query required");

            var results = await _service.SearchTranscriptionsAsync(q);
            return Ok(results);
        }

        /// <summary>
        /// Get sentiment summary
        /// </summary>
        [HttpGet("analytics/sentiment")]
        public async Task<ActionResult> GetSentimentAnalytics()
        {
            var summary = await _service.GetSentimentSummaryAsync();
            return Ok(new
            {
                positive = summary.GetValueOrDefault("positive", 0),
                neutral = summary.GetValueOrDefault("neutral", 0),
                negative = summary.GetValueOrDefault("negative", 0),
                total = summary.Values.Sum()
            });
        }
    }
}
