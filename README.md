# Call Transcription Analyzer

Automated call transcription, sentiment analysis, and key-insight extraction using AI. Built with .NET/C# and PostgreSQL.

## Features

- 🎙️ **Audio Transcription**: Convert call audio to text using Gemini
- 😊 **Sentiment Analysis**: Detect caller sentiment (positive, neutral, negative)
- 🔑 **Key Phrase Extraction**: Automatically identify important discussion points
- ✅ **Action Item Tracking**: Extract follow-up tasks from calls
- 🔍 **Full-Text Search**: Search transcriptions and insights
- 📊 **Call Analytics**: Sentiment summary and trends
- 📱 **RESTful API**: Complete API documentation with Swagger

## Tech Stack

- **Language**: C# 12 (.NET 8)
- **Database**: PostgreSQL 15
- **AI**: Google Gemini API
- **Framework**: ASP.NET Core 8
- **ORM**: Entity Framework Core
- **API Docs**: Swagger/OpenAPI

## Getting Started

### Prerequisites

- .NET 8 SDK
- PostgreSQL 15+
- Google Gemini API Key
- Docker & Docker Compose (optional)

### Run with Docker

```bash
docker-compose up --build
```

API available at: http://localhost:5000
Swagger UI: http://localhost:5000/swagger

### Local Development

```bash
cd CallTranscriber.API
dotnet restore
dotnet ef database update
dotnet run
```

## API Endpoints

### Calls

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/calls` | List all calls |
| GET | `/api/calls/{id}` | Get call details with transcription |
| POST | `/api/calls` | Create call and transcribe |
| GET | `/api/calls/search?q=...` | Search transcriptions |
| GET | `/api/calls/analytics/sentiment` | Get sentiment summary |

### Example: Create and Transcribe a Call

```bash
curl -X POST http://localhost:5000/api/calls \
  -H "Content-Type: application/json" \
  -d '{
    "callerName": "John Smith",
    "callerPhone": "+1-555-1234",
    "receiverPhone": "+1-555-5678",
    "audioUrl": "https://example.com/call.wav"
  }'
```

### Example: Get Sentiment Analytics

```
GET /api/calls/analytics/sentiment
```

Response:
```json
{
  "positive": 5,
  "neutral": 12,
  "negative": 3,
  "total": 20
}
```

## Database Schema

### Calls Table
- `Id` (UUID, PK)
- `CallerName` (string)
- `CallerPhone` (string)
- `ReceiverPhone` (string)
- `CreatedAt` (timestamp)
- `DurationSeconds` (int)
- `AudioFileUrl` (string)
- `Status` (string: pending, transcribed, analyzed)

### CallTranscriptions Table
- `Id` (UUID, PK)
- `CallId` (UUID, FK)
- `TranscriptText` (text)
- `Sentiment` (string: positive, neutral, negative)
- `KeyPhrases` (string array)
- `ActionItems` (string array)
- `ConfidenceScore` (decimal)
- `TranscribedAt` (timestamp)

## Testing

Tests are prepared in project structure. Run with:

```bash
dotnet test
```

## License

MIT
