namespace CallTranscriber.API.Models
{
    /// <summary>
    /// Represents a recorded call with metadata
    /// </summary>
    public class Call
    {
        public Guid Id { get; set; }
        public string? CallerName { get; set; }
        public string CallerPhone { get; set; } = string.Empty;
        public string ReceiverPhone { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public int DurationSeconds { get; set; }
        public string? AudioFileUrl { get; set; }
        public string Status { get; set; } = "pending"; // pending, transcribed, analyzed
        
        public ICollection<CallTranscription> Transcriptions { get; set; } = new List<CallTranscription>();
    }

    /// <summary>
    /// Transcription and analysis of a call
    /// </summary>
    public class CallTranscription
    {
        public Guid Id { get; set; }
        public Guid CallId { get; set; }
        public Call? Call { get; set; }
        public string TranscriptText { get; set; } = string.Empty;
        public string Sentiment { get; set; } = "neutral"; // positive, neutral, negative
        public List<string> KeyPhrases { get; set; } = new();
        public List<string> ActionItems { get; set; } = new();
        public decimal ConfidenceScore { get; set; }
        public DateTime TranscribedAt { get; set; }
    }
}
