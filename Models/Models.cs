using System.Text.Json.Serialization;

namespace Dickless.Sdk.Models;

// ---------------------------------------------------------------------------
// Content Moderation
// ---------------------------------------------------------------------------

public record ModerationCategory(
    [property: JsonPropertyName("label")] string Label,
    [property: JsonPropertyName("confidence")] double Confidence,
    [property: JsonPropertyName("flagged")] bool Flagged
);

public record ModerateResponse(
    [property: JsonPropertyName("safe")] bool Safe,
    [property: JsonPropertyName("categories")] List<ModerationCategory> Categories,
    [property: JsonPropertyName("overallScore")] double OverallScore
);

// ---------------------------------------------------------------------------
// PII Redaction
// ---------------------------------------------------------------------------

public record RedactedEntity(
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("original")] string Original,
    [property: JsonPropertyName("start")] int Start,
    [property: JsonPropertyName("end")] int End
);

public record RedactResponse(
    [property: JsonPropertyName("redacted")] string Redacted,
    [property: JsonPropertyName("entities")] List<RedactedEntity> Entities,
    [property: JsonPropertyName("entityCount")] int EntityCount
);

// ---------------------------------------------------------------------------
// AI Chat Gateway
// ---------------------------------------------------------------------------

public record ChatMessage(
    [property: JsonPropertyName("role")] string Role,
    [property: JsonPropertyName("content")] string Content
);

public record ChatChoice(
    [property: JsonPropertyName("message")] ChatMessage Message,
    [property: JsonPropertyName("finish_reason")] string? FinishReason
);

public record ChatUsage(
    [property: JsonPropertyName("prompt_tokens")] int PromptTokens,
    [property: JsonPropertyName("completion_tokens")] int CompletionTokens,
    [property: JsonPropertyName("total_tokens")] int TotalTokens
);

public record ChatResponse(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("model")] string Model,
    [property: JsonPropertyName("provider")] string Provider,
    [property: JsonPropertyName("choices")] List<ChatChoice> Choices,
    [property: JsonPropertyName("usage")] ChatUsage Usage
);

public class ChatRequest
{
    [JsonPropertyName("model")]
    public string Model { get; set; } = string.Empty;

    [JsonPropertyName("messages")]
    public List<ChatMessage> Messages { get; set; } = new();

    [JsonPropertyName("provider")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Provider { get; set; }

    [JsonPropertyName("temperature")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Temperature { get; set; }

    [JsonPropertyName("max_tokens")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? MaxTokens { get; set; }

    [JsonPropertyName("stream")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool Stream { get; set; }

    [JsonPropertyName("gateway_mode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? GatewayMode { get; set; }
}

// ---------------------------------------------------------------------------
// Prompt Sanitizer
// ---------------------------------------------------------------------------

public record ThreatSpan(
    [property: JsonPropertyName("start")] int Start,
    [property: JsonPropertyName("end")] int End
);

public record DetectedThreat(
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("pattern")] string Pattern,
    [property: JsonPropertyName("confidence")] double Confidence,
    [property: JsonPropertyName("span")] ThreatSpan? Span
);

public record SanitizeResponse(
    [property: JsonPropertyName("clean")] bool Clean,
    [property: JsonPropertyName("sanitized")] string Sanitized,
    [property: JsonPropertyName("threatScore")] double ThreatScore,
    [property: JsonPropertyName("threats")] List<DetectedThreat> Threats
);

// ---------------------------------------------------------------------------
// URL Shortener
// ---------------------------------------------------------------------------

public record ShortenResponse(
    [property: JsonPropertyName("code")] string Code,
    [property: JsonPropertyName("shortUrl")] string ShortUrl,
    [property: JsonPropertyName("targetUrl")] string TargetUrl,
    [property: JsonPropertyName("qrCode")] string? QrCode
);

public record ShortUrlStats(
    [property: JsonPropertyName("code")] string Code,
    [property: JsonPropertyName("targetUrl")] string TargetUrl,
    [property: JsonPropertyName("clicks")] int Clicks,
    [property: JsonPropertyName("createdAt")] string CreatedAt
);

// ---------------------------------------------------------------------------
// Roast
// ---------------------------------------------------------------------------

public record RoastResponse(
    [property: JsonPropertyName("roast")] string Roast,
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("severity")] string Severity
);

// ---------------------------------------------------------------------------
// Credits / Billing
// ---------------------------------------------------------------------------

public record CreditBalance(
    [property: JsonPropertyName("balanceCents")] int BalanceCents,
    [property: JsonPropertyName("lifetimePurchasedCents")] int LifetimePurchasedCents,
    [property: JsonPropertyName("lifetimeUsedCents")] int LifetimeUsedCents,
    [property: JsonPropertyName("lastToppedUp")] string? LastToppedUp
);

public record CreditTransaction(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("amountCents")] int AmountCents,
    [property: JsonPropertyName("balanceAfterCents")] int BalanceAfterCents,
    [property: JsonPropertyName("description")] string Description,
    [property: JsonPropertyName("aiProvider")] string? AiProvider,
    [property: JsonPropertyName("model")] string? Model,
    [property: JsonPropertyName("tokensUsed")] int? TokensUsed,
    [property: JsonPropertyName("createdAt")] string CreatedAt
);

// ---------------------------------------------------------------------------
// Validate
// ---------------------------------------------------------------------------

public record ValidateResponse(
    [property: JsonPropertyName("valid")] bool Valid,
    [property: JsonPropertyName("errors")] List<string> Errors,
    [property: JsonPropertyName("warnings")] List<string> Warnings
);

// ---------------------------------------------------------------------------
// OCR
// ---------------------------------------------------------------------------

public record OcrResponse(
    [property: JsonPropertyName("text")] string Text,
    [property: JsonPropertyName("confidence")] double Confidence,
    [property: JsonPropertyName("language")] string? Language
);

// ---------------------------------------------------------------------------
// Translate
// ---------------------------------------------------------------------------

public record TranslateResponse(
    [property: JsonPropertyName("translated")] string Translated,
    [property: JsonPropertyName("sourceLanguage")] string SourceLanguage,
    [property: JsonPropertyName("targetLanguage")] string TargetLanguage,
    [property: JsonPropertyName("model")] string? Model
);

// ---------------------------------------------------------------------------
// Screenshot
// ---------------------------------------------------------------------------

public record ScreenshotResponse(
    [property: JsonPropertyName("image")] string Image,
    [property: JsonPropertyName("format")] string Format,
    [property: JsonPropertyName("width")] int Width,
    [property: JsonPropertyName("height")] int Height,
    [property: JsonPropertyName("url")] string Url
);

// ---------------------------------------------------------------------------
// Sentiment
// ---------------------------------------------------------------------------

public record SentimentResponse(
    [property: JsonPropertyName("sentiment")] string Sentiment,
    [property: JsonPropertyName("score")] double Score,
    [property: JsonPropertyName("granularity")] string? Granularity
);

// ---------------------------------------------------------------------------
// Summarize
// ---------------------------------------------------------------------------

public record SummarizeResponse(
    [property: JsonPropertyName("summary")] string Summary,
    [property: JsonPropertyName("wordCount")] int WordCount,
    [property: JsonPropertyName("format")] string? Format
);

// ---------------------------------------------------------------------------
// Internal API envelope types
// ---------------------------------------------------------------------------

internal record ApiError(
    [property: JsonPropertyName("code")] string Code,
    [property: JsonPropertyName("message")] string Message
);

internal record ApiResponse<T>(
    [property: JsonPropertyName("success")] bool Success,
    [property: JsonPropertyName("data")] T? Data,
    [property: JsonPropertyName("error")] ApiError? Error
);
