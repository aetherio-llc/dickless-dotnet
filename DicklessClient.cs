using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Dickless.Sdk.Models;

namespace Dickless.Sdk;

/// <summary>
/// Official .NET client for the dickless.io API platform.
/// </summary>
public class DicklessClient : IDisposable
{
    private readonly HttpClient _http;
    private readonly string _apiKey;
    private readonly string _baseUrl;
    private readonly string? _defaultGatewayMode;
    private readonly JsonSerializerOptions _jsonOptions;

    /// <summary>
    /// Creates a new dickless.io API client.
    /// </summary>
    /// <param name="apiKey">Your API key (used as a Bearer token).</param>
    /// <param name="baseUrl">Override the default API base URL.</param>
    /// <param name="defaultGatewayMode">
    /// Default gateway mode applied to chat requests that do not specify one.
    /// </param>
    public DicklessClient(
        string apiKey,
        string baseUrl = "https://dickless.io",
        string? defaultGatewayMode = null)
    {
        _apiKey = apiKey ?? throw new ArgumentNullException(nameof(apiKey));
        _baseUrl = baseUrl.TrimEnd('/');
        _defaultGatewayMode = defaultGatewayMode;

        _http = new HttpClient();
        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", _apiKey);
        _http.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));

        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
        };
    }

    // -----------------------------------------------------------------------
    // Internal request helper
    // -----------------------------------------------------------------------

    private async Task<T> RequestAsync<T>(
        HttpMethod method,
        string path,
        object? body = null)
    {
        var url = $"{_baseUrl}{path}";

        using var request = new HttpRequestMessage(method, url);

        if (body is not null)
        {
            var json = JsonSerializer.Serialize(body, _jsonOptions);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        using var response = await _http.SendAsync(request).ConfigureAwait(false);
        var responseBody = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

        var envelope = JsonSerializer.Deserialize<ApiResponse<T>>(responseBody, _jsonOptions);

        if (envelope is null)
        {
            throw new DicklessException(
                $"Failed to deserialize API response (HTTP {(int)response.StatusCode})",
                "DESERIALIZATION_ERROR");
        }

        if (!envelope.Success || envelope.Data is null)
        {
            var code = envelope.Error?.Code ?? "UNKNOWN_ERROR";
            var message = envelope.Error?.Message
                          ?? $"API request failed with status {(int)response.StatusCode}";
            throw new DicklessException(message, code);
        }

        return envelope.Data;
    }

    // -----------------------------------------------------------------------
    // Content Moderation
    // -----------------------------------------------------------------------

    /// <summary>
    /// Analyze text for toxicity, hate speech, violence, and other harmful content.
    /// </summary>
    public Task<ModerateResponse> ModerateTextAsync(string text)
    {
        return RequestAsync<ModerateResponse>(
            HttpMethod.Post,
            "/api/v1/moderate/text",
            new { text });
    }

    /// <summary>
    /// Analyze an image for NSFW or harmful visual content.
    /// </summary>
    /// <param name="image">Image URL or base64-encoded data.</param>
    /// <param name="format">Optional image format hint (e.g. "png", "jpeg", "webp").</param>
    public Task<ModerateResponse> ModerateImageAsync(string image, string? format = null)
    {
        return RequestAsync<ModerateResponse>(
            HttpMethod.Post,
            "/api/v1/moderate/image",
            new { image, format });
    }

    // -----------------------------------------------------------------------
    // PII Redaction
    // -----------------------------------------------------------------------

    /// <summary>
    /// Strip personally identifiable information from text.
    /// </summary>
    /// <param name="text">The text to redact.</param>
    /// <param name="entities">Optional list of entity types to redact.</param>
    public Task<RedactResponse> RedactAsync(string text, string[]? entities = null)
    {
        return RequestAsync<RedactResponse>(
            HttpMethod.Post,
            "/api/v1/redact",
            new { text, entities });
    }

    // -----------------------------------------------------------------------
    // AI Chat Gateway
    // -----------------------------------------------------------------------

    /// <summary>
    /// Send a chat completion request through the unified AI gateway.
    /// </summary>
    public Task<ChatResponse> ChatAsync(ChatRequest request)
    {
        if (request.GatewayMode is null && _defaultGatewayMode is not null)
        {
            request.GatewayMode = _defaultGatewayMode;
        }

        return RequestAsync<ChatResponse>(
            HttpMethod.Post,
            "/api/v1/ai/chat",
            request);
    }

    // -----------------------------------------------------------------------
    // Credits / Billing
    // -----------------------------------------------------------------------

    /// <summary>
    /// Get the current credit balance for the authenticated account.
    /// </summary>
    public Task<CreditBalance> GetCreditBalanceAsync()
    {
        return RequestAsync<CreditBalance>(
            HttpMethod.Get,
            "/api/v1/ai/manage/credits/balance");
    }

    /// <summary>
    /// Get credit transaction history for the authenticated account.
    /// </summary>
    public Task<List<CreditTransaction>> GetCreditTransactionsAsync()
    {
        return RequestAsync<List<CreditTransaction>>(
            HttpMethod.Get,
            "/api/v1/ai/manage/credits/transactions");
    }

    // -----------------------------------------------------------------------
    // Prompt Sanitizer
    // -----------------------------------------------------------------------

    /// <summary>
    /// Detect and neutralize prompt injection attacks.
    /// </summary>
    /// <param name="prompt">The prompt text to analyze.</param>
    /// <param name="strict">When true, applies stricter detection rules.</param>
    public Task<SanitizeResponse> SanitizeAsync(string prompt, bool strict = false)
    {
        return RequestAsync<SanitizeResponse>(
            HttpMethod.Post,
            "/api/v1/sanitize",
            new { prompt, strict });
    }

    // -----------------------------------------------------------------------
    // URL Shortener
    // -----------------------------------------------------------------------

    /// <summary>
    /// Create a short URL with an optional QR code.
    /// </summary>
    /// <param name="url">The target URL to shorten.</param>
    /// <param name="customCode">Optional custom short code.</param>
    public Task<ShortenResponse> ShortenAsync(string url, string? customCode = null)
    {
        return RequestAsync<ShortenResponse>(
            HttpMethod.Post,
            "/api/v1/shorten",
            new { url, customCode });
    }

    /// <summary>
    /// Get click analytics for a shortened URL.
    /// </summary>
    /// <param name="code">The short URL code.</param>
    public Task<ShortUrlStats> GetShortUrlStatsAsync(string code)
    {
        return RequestAsync<ShortUrlStats>(
            HttpMethod.Get,
            $"/api/v1/shorten/{code}/stats");
    }

    // -----------------------------------------------------------------------
    // Roast Generator
    // -----------------------------------------------------------------------

    /// <summary>
    /// Generate an AI-powered roast of text content.
    /// </summary>
    /// <param name="text">The text to roast.</param>
    /// <param name="type">Roast type (e.g. "resume", "landing_page", "code", "linkedin", "general").</param>
    /// <param name="severity">Roast severity ("mild", "medium", or "brutal").</param>
    public Task<RoastResponse> RoastAsync(
        string text,
        string type = "general",
        string severity = "brutal")
    {
        return RequestAsync<RoastResponse>(
            HttpMethod.Post,
            "/api/v1/roast",
            new { text, type, severity });
    }

    // -----------------------------------------------------------------------
    // Validate
    // -----------------------------------------------------------------------

    /// <summary>
    /// Validate a value against a given type.
    /// </summary>
    /// <param name="type">The validation type.</param>
    /// <param name="value">The value to validate.</param>
    /// <param name="deep">Optional deep validation flag.</param>
    public Task<ValidateResponse> ValidateAsync(string type, string value, bool? deep = null)
    {
        return RequestAsync<ValidateResponse>(
            HttpMethod.Post,
            "/api/v1/validate",
            new { type, value, deep });
    }

    // -----------------------------------------------------------------------
    // OCR
    // -----------------------------------------------------------------------

    /// <summary>
    /// Extract text from an image using OCR.
    /// </summary>
    /// <param name="image">Image URL or base64-encoded data.</param>
    /// <param name="format">Optional image format hint.</param>
    /// <param name="language">Optional language hint.</param>
    public Task<OcrResponse> OcrAsync(string image, string? format = null, string? language = null)
    {
        return RequestAsync<OcrResponse>(
            HttpMethod.Post,
            "/api/v1/ocr",
            new { image, format, language });
    }

    // -----------------------------------------------------------------------
    // Translate
    // -----------------------------------------------------------------------

    /// <summary>
    /// Translate text to a target language.
    /// </summary>
    /// <param name="text">The text to translate.</param>
    /// <param name="to">Target language code.</param>
    /// <param name="from">Optional source language code.</param>
    /// <param name="model">Optional translation model.</param>
    public Task<TranslateResponse> TranslateAsync(
        string text,
        string to,
        string? from = null,
        string? model = null)
    {
        return RequestAsync<TranslateResponse>(
            HttpMethod.Post,
            "/api/v1/translate",
            new { text, to, from, model });
    }

    // -----------------------------------------------------------------------
    // Screenshot
    // -----------------------------------------------------------------------

    /// <summary>
    /// Capture a screenshot of a web page.
    /// </summary>
    /// <param name="url">The URL to screenshot.</param>
    /// <param name="format">Optional image format.</param>
    /// <param name="width">Optional viewport width.</param>
    /// <param name="height">Optional viewport height.</param>
    /// <param name="fullPage">Optional full-page capture flag.</param>
    /// <param name="waitFor">Optional CSS selector or event to wait for.</param>
    public Task<ScreenshotResponse> ScreenshotAsync(
        string url,
        string? format = null,
        int? width = null,
        int? height = null,
        bool? fullPage = null,
        string? waitFor = null)
    {
        return RequestAsync<ScreenshotResponse>(
            HttpMethod.Post,
            "/api/v1/screenshot",
            new { url, format, width, height, fullPage, waitFor });
    }

    // -----------------------------------------------------------------------
    // Sentiment
    // -----------------------------------------------------------------------

    /// <summary>
    /// Analyze the sentiment of text.
    /// </summary>
    /// <param name="text">The text to analyze.</param>
    /// <param name="granularity">Optional granularity level.</param>
    public Task<SentimentResponse> SentimentAsync(string text, string? granularity = null)
    {
        return RequestAsync<SentimentResponse>(
            HttpMethod.Post,
            "/api/v1/sentiment",
            new { text, granularity });
    }

    // -----------------------------------------------------------------------
    // Summarize
    // -----------------------------------------------------------------------

    /// <summary>
    /// Summarize text or a web page.
    /// </summary>
    /// <param name="text">Optional text to summarize.</param>
    /// <param name="url">Optional URL to summarize.</param>
    /// <param name="maxLength">Optional maximum summary length.</param>
    /// <param name="format">Optional output format.</param>
    public Task<SummarizeResponse> SummarizeAsync(
        string? text = null,
        string? url = null,
        int? maxLength = null,
        string? format = null)
    {
        return RequestAsync<SummarizeResponse>(
            HttpMethod.Post,
            "/api/v1/summarize",
            new { text, url, maxLength, format });
    }

    // -----------------------------------------------------------------------
    // IDisposable
    // -----------------------------------------------------------------------

    /// <summary>
    /// Disposes the underlying HttpClient.
    /// </summary>
    public void Dispose()
    {
        _http.Dispose();
        GC.SuppressFinalize(this);
    }
}
