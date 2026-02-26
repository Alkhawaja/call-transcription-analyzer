namespace CallTranscriber.API.DTOs
{
    public class CreateCallDto
    {
        public string CallerName { get; set; } = string.Empty;
        public string CallerPhone { get; set; } = string.Empty;
        public string ReceiverPhone { get; set; } = string.Empty;
        public string AudioUrl { get; set; } = string.Empty;
    }

    public class CallDto
    {
        public Guid Id { get; set; }
        public string? CallerName { get; set; }
        public string CallerPhone { get; set; } = string.Empty;
        public string ReceiverPhone { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public int DurationSeconds { get; set; }
        public string Status { get; set; } = "pending";
        public TranscriptionDto? Transcription { get; set; }
    }

    public class TranscriptionDto
    {
        public Guid Id { get; set; }
        public string TranscriptText { get; set; } = string.Empty;
        public string Sentiment { get; set; } = "neutral";
        public List<string> KeyPhrases { get; set; } = new();
        public List<string> ActionItems { get; set; } = new();
        public decimal ConfidenceScore { get; set; }
        public DateTime TranscribedAt { get; set; }
    }
}
