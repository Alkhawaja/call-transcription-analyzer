using Google.Generative.AI;
using System.Text.Json;

namespace CallTranscriber.API.Services
{
    /// <summary>
    /// Service for Gemini API integration - transcription, sentiment, and analysis
    /// </summary>
    public class GeminiTranscriptionService
    {
        private readonly GenerativeModel _model;
        private readonly ILogger<GeminiTranscriptionService> _logger;

        public GeminiTranscriptionService(IConfiguration config, ILogger<GeminiTranscriptionService> logger)
        {
            _logger = logger;
            var apiKey = config["Gemini:ApiKey"];
            if (string.IsNullOrEmpty(apiKey))
                throw new ArgumentException("Gemini API key is required");

            var client = new GenerativeAI(apiKey);
            _model = client.GenerativeModel("gemini-1.5-flash");
        }

        /// <summary>
        /// Simulate transcription from audio file (in production, use actual speech-to-text service)
        /// </summary>
        public async Task<string> TranscribeAudioAsync(string audioUrl)
        {
            try
            {
                var prompt = $@"You are simulating a speech-to-text service. 
                For the audio file at '{audioUrl}', provide a realistic business call transcript 
                (about 200 words) between a customer service representative and a customer discussing a product issue.
                Return ONLY the transcript text, nothing else.";

                var response = await _model.GenerateContentAsync(prompt);
                return response.Text ?? "Transcription failed";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Transcription error");
                return "Unable to transcribe audio";
            }
        }

        /// <summary>
        /// Analyze sentiment of transcription
        /// </summary>
        public async Task<string> AnalyzeSentimentAsync(string transcript)
        {
            try
            {
                var prompt = $@"Analyze the sentiment of this call transcript. 
                Respond with ONLY one word: 'positive', 'neutral', or 'negative'.
                
                Transcript: {transcript}";

                var response = await _model.GenerateContentAsync(prompt);
                var sentiment = response.Text?.Trim().ToLower() ?? "neutral";
                return sentiment.Contains("positive") ? "positive" 
                    : sentiment.Contains("negative") ? "negative" 
                    : "neutral";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Sentiment analysis error");
                return "neutral";
            }
        }

        /// <summary>
        /// Extract key phrases and action items
        /// </summary>
        public async Task<(List<string> KeyPhrases, List<string> ActionItems)> ExtractInsightsAsync(string transcript)
        {
            try
            {
                var prompt = $@"Extract insights from this call transcript.
                Return a JSON object with:
                - ""keyPhrases"": array of 3-5 key points discussed
                - ""actionItems"": array of tasks/follow-ups mentioned
                
                Only return valid JSON, no other text.
                
                Transcript: {transcript}";

                var response = await _model.GenerateContentAsync(prompt);
                var json = response.Text ?? "{}";

                // Clean JSON if wrapped in markdown
                json = json.Replace("```json", "").Replace("```", "").Trim();

                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                var keyPhrases = root.TryGetProperty("keyPhrases", out var kp)
                    ? kp.EnumerateArray().Select(e => e.GetString() ?? "").Where(s => !string.IsNullOrEmpty(s)).ToList()
                    : new List<string>();

                var actionItems = root.TryGetProperty("actionItems", out var ai)
                    ? ai.EnumerateArray().Select(e => e.GetString() ?? "").Where(s => !string.IsNullOrEmpty(s)).ToList()
                    : new List<string>();

                return (keyPhrases, actionItems);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Insights extraction error");
                return (new List<string>(), new List<string>());
            }
        }
    }
}
