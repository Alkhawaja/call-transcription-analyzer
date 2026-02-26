using CallTranscriber.API.Data;
using CallTranscriber.API.Models;
using Microsoft.EntityFrameworkCore;

namespace CallTranscriber.API.Services
{
    /// <summary>
    /// Service for managing calls and transcriptions
    /// </summary>
    public class CallTranscriptionService
    {
        private readonly CallTranscriberContext _context;
        private readonly GeminiTranscriptionService _geminiService;
        private readonly ILogger<CallTranscriptionService> _logger;

        public CallTranscriptionService(
            CallTranscriberContext context,
            GeminiTranscriptionService geminiService,
            ILogger<CallTranscriptionService> logger)
        {
            _context = context;
            _geminiService = geminiService;
            _logger = logger;
        }

        /// <summary>
        /// Get all calls with transcriptions
        /// </summary>
        public async Task<List<Call>> GetAllCallsAsync(string? searchTerm = null, string? sentiment = null)
        {
            var query = _context.Calls
                .Include(c => c.Transcriptions)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(c =>
                    c.CallerName.Contains(searchTerm) ||
                    c.CallerPhone.Contains(searchTerm));
            }

            if (!string.IsNullOrEmpty(sentiment))
            {
                query = query.Where(c =>
                    c.Transcriptions.Any(t => t.Sentiment == sentiment));
            }

            return await query.OrderByDescending(c => c.CreatedAt).ToListAsync();
        }

        /// <summary>
        /// Get a specific call with full transcription details
        /// </summary>
        public async Task<Call?> GetCallByIdAsync(Guid id)
        {
            return await _context.Calls
                .Include(c => c.Transcriptions)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        /// <summary>
        /// Create a new call record and transcribe + analyze it
        /// </summary>
        public async Task<Call> CreateAndTranscribeCallAsync(string callerName, string callerPhone, string receiverPhone, string audioUrl)
        {
            var call = new Call
            {
                Id = Guid.NewGuid(),
                CallerName = callerName,
                CallerPhone = callerPhone,
                ReceiverPhone = receiverPhone,
                AudioFileUrl = audioUrl,
                CreatedAt = DateTime.UtcNow,
                DurationSeconds = 120,
                Status = "pending"
            };

            _context.Calls.Add(call);
            await _context.SaveChangesAsync();

            // Transcribe
            _logger.LogInformation("Transcribing call {CallId}", call.Id);
            var transcript = await _geminiService.TranscribeAudioAsync(audioUrl);

            // Analyze sentiment
            var sentiment = await _geminiService.AnalyzeSentimentAsync(transcript);

            // Extract insights
            var (keyPhrases, actionItems) = await _geminiService.ExtractInsightsAsync(transcript);

            // Create transcription record
            var transcription = new CallTranscription
            {
                Id = Guid.NewGuid(),
                CallId = call.Id,
                TranscriptText = transcript,
                Sentiment = sentiment,
                KeyPhrases = keyPhrases,
                ActionItems = actionItems,
                ConfidenceScore = 0.92m,
                TranscribedAt = DateTime.UtcNow
            };

            _context.Transcriptions.Add(transcription);
            call.Status = "analyzed";
            await _context.SaveChangesAsync();

            _logger.LogInformation("Call {CallId} transcribed and analyzed", call.Id);
            return call;
        }

        /// <summary>
        /// Search transcriptions by content
        /// </summary>
        public async Task<List<CallTranscription>> SearchTranscriptionsAsync(string searchText)
        {
            return await _context.Transcriptions
                .Where(t => t.TranscriptText.Contains(searchText) ||
                           t.KeyPhrases.Any(kp => kp.Contains(searchText)))
                .OrderByDescending(t => t.TranscribedAt)
                .ToListAsync();
        }

        /// <summary>
        /// Get sentiment analysis summary
        /// </summary>
        public async Task<Dictionary<string, int>> GetSentimentSummaryAsync()
        {
            var transcriptions = await _context.Transcriptions.ToListAsync();
            return transcriptions
                .GroupBy(t => t.Sentiment)
                .ToDictionary(g => g.Key, g => g.Count());
        }
    }
}
