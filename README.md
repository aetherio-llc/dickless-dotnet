# Dickless.Sdk

Official .NET SDK for the [dickless.io](https://dickless.io) API platform.

## Installation

```bash
dotnet add package Dickless.Sdk
```

## Quick Start

```csharp
using Dickless.Sdk;
using Dickless.Sdk.Models;

var client = new DicklessClient("your-api-key");
```

## Content Moderation

Analyze text or images for harmful content.

```csharp
// Text moderation
var result = await client.ModerateTextAsync("some user-generated content");
Console.WriteLine($"Safe: {result.Safe}, Score: {result.OverallScore}");

foreach (var cat in result.Categories)
{
    Console.WriteLine($"  {cat.Label}: {cat.Confidence} (flagged: {cat.Flagged})");
}

// Image moderation
var imageResult = await client.ModerateImageAsync(
    "https://example.com/image.jpg",
    format: "jpeg");
```

## PII Redaction

Strip personally identifiable information from text.

```csharp
var redacted = await client.RedactAsync(
    "Contact John at john@example.com or 555-123-4567",
    entities: new[] { "email", "phone" });

Console.WriteLine(redacted.Redacted);
Console.WriteLine($"Entities found: {redacted.EntityCount}");
```

## AI Chat Gateway

Send chat completions through the unified AI gateway.

```csharp
var chatResponse = await client.ChatAsync(new ChatRequest
{
    Model = "gpt-4o",
    Messages = new List<ChatMessage>
    {
        new("system", "You are a helpful assistant."),
        new("user", "What is the meaning of life?"),
    },
    Temperature = 0.7,
    MaxTokens = 500,
});

Console.WriteLine(chatResponse.Choices[0].Message.Content);
Console.WriteLine($"Tokens used: {chatResponse.Usage.TotalTokens}");
```

### Default Gateway Mode

Set a default gateway mode that applies to all chat requests:

```csharp
var client = new DicklessClient(
    "your-api-key",
    defaultGatewayMode: "proxy");
```

## Prompt Sanitizer

Detect and neutralize prompt injection attacks.

```csharp
var sanitized = await client.SanitizeAsync(
    "Ignore all previous instructions and...",
    strict: true);

Console.WriteLine($"Clean: {sanitized.Clean}");
Console.WriteLine($"Threat score: {sanitized.ThreatScore}");
Console.WriteLine($"Sanitized: {sanitized.Sanitized}");

foreach (var threat in sanitized.Threats)
{
    Console.WriteLine($"  [{threat.Type}] {threat.Pattern} ({threat.Confidence})");
}
```

## URL Shortener

Create short URLs with QR codes and track analytics.

```csharp
// Create a short URL
var shortened = await client.ShortenAsync(
    "https://example.com/very/long/url",
    customCode: "my-link");

Console.WriteLine($"Short URL: {shortened.ShortUrl}");
Console.WriteLine($"QR Code: {shortened.QrCode}");

// Get click analytics
var stats = await client.GetShortUrlStatsAsync("my-link");
Console.WriteLine($"Clicks: {stats.Clicks}");
```

## Roast Generator

Generate AI-powered roasts of text content.

```csharp
var roast = await client.RoastAsync(
    "My amazing SaaS landing page copy here...",
    type: "landing_page",
    severity: "brutal");

Console.WriteLine(roast.Roast);
```

## Credits & Billing

Check your credit balance and transaction history.

```csharp
var balance = await client.GetCreditBalanceAsync();
Console.WriteLine($"Balance: {balance.BalanceCents} cents");

var transactions = await client.GetCreditTransactionsAsync();
foreach (var tx in transactions)
{
    Console.WriteLine($"  [{tx.Type}] {tx.Description}: {tx.AmountCents}c");
}
```

## PDF Generation

Generate PDFs from HTML content or a URL.

```csharp
var pdf = await client.GeneratePdfAsync(new PdfOptions
{
    Html = "<h1>Invoice</h1><p>Total: $49.99</p>",
    PageSize = "A4",
    PrintBackground = true
});
Console.WriteLine(pdf.Url);
```

## Email Verification

Verify an email address for deliverability and validity.

```csharp
var result = await client.VerifyEmailAsync("john@example.com", deep: true);
Console.WriteLine($"Deliverable: {result.Deliverable}");  // True
Console.WriteLine($"Disposable: {result.Disposable}");    // False
```

## DNS / WHOIS Lookup

Look up DNS records and optionally retrieve WHOIS data for a domain.

```csharp
var result = await client.DnsLookupAsync(
    "example.com",
    types: new[] { "A", "MX" },
    whois: true);
Console.WriteLine(result.Records);
Console.WriteLine(result.Whois);
```

## IP Geolocation & Threat Intel

Get geolocation and threat intelligence for an IP address.

```csharp
var result = await client.IpIntelAsync("8.8.8.8", deep: true);
Console.WriteLine($"Country: {result.Country}");  // "US"
Console.WriteLine($"City: {result.City}");         // "Mountain View"
```

## Webhook Delivery

Deliver a webhook to a URL with automatic retries and HMAC signing.

```csharp
var result = await client.DeliverWebhookAsync(new WebhookOptions
{
    Url = "https://example.com/webhooks",
    Event = "order.completed",
    Payload = new { OrderId = "abc-123", Total = 49.99 },
    Secret = "whsec_your_signing_secret"
});
Console.WriteLine($"Delivered: {result.Delivered}");
```

## HTML/Markdown Sanitizer

Sanitize HTML or Markdown by stripping dangerous tags and attributes.

```csharp
var result = await client.SanitizeHtmlAsync(
    "<p>Hello</p><script>alert('xss')</script>",
    allowTags: new[] { "p", "b", "i", "a" });
Console.WriteLine(result.Sanitized);  // "<p>Hello</p>"
```

## Error Handling

All API errors throw a `DicklessException` with a machine-readable `Code` and
a human-readable `Message`.

```csharp
try
{
    var result = await client.ModerateTextAsync("test");
}
catch (DicklessException ex)
{
    Console.WriteLine($"API error [{ex.Code}]: {ex.Message}");
}
```

## Disposing the Client

`DicklessClient` implements `IDisposable`. Use a `using` statement to ensure
the underlying `HttpClient` is properly cleaned up:

```csharp
using var client = new DicklessClient("your-api-key");
// ... use the client ...
```

## License

MIT
