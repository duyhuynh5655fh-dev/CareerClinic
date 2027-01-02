namespace CareerClinic.Services.JobApplication.Extraction;

using System.Text.Json;
using System.Net.Http.Json;
using CareerClinic.Models;
using CareerClinic.Models.DTOs;
using HtmlAgilityPack;

public class JobExtractionService : IJobExtractionService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<JobExtractionService> _logger;
    private readonly IConfiguration _configuration;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public JobExtractionService(
        HttpClient httpClient,
        ILogger<JobExtractionService> logger,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _logger = logger;
        _configuration = configuration;

        // Avoid getting blocked by basic bot filters on career portals
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
    }

    public async Task<JobPostingDto?> ExtractJobPostingAsync(
        JobPostingExtractionRequest request,
        CancellationToken ct = default)
    {
        string rawText;

        // Determine mode: prefer URL if provided, otherwise use pasted text
        if (!string.IsNullOrWhiteSpace(request.JdUrl))
        {
            rawText = await CrawlJobUrlAsync(request.JdUrl, ct);
        }
        else if (!string.IsNullOrWhiteSpace(request.JdText))
        {
            rawText = request.JdText.Trim();
        }
        else
        {
            throw new ArgumentException("Either JdText or JdUrl must be provided.");
        }

        if (string.IsNullOrWhiteSpace(rawText))
        {
            return null;
        }

        return await ParseWithLlmAsync(rawText, ct);
    }

    private async Task<string> CrawlJobUrlAsync(string url, CancellationToken ct)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException("Invalid job posting URL.", nameof(url));
        }

        _logger.LogInformation("Crawling job posting URL: {Url}", uri);

        var html = await _httpClient.GetStringAsync(uri, ct);

        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        // Remove non-content nodes to reduce noise and token usage
        var noiseNodes = doc.DocumentNode.SelectNodes("//script|//style|//noscript|//svg|//header|//footer|//nav");
        if (noiseNodes != null)
        {
            foreach (var node in noiseNodes)
            {
                node.Remove();
            }
        }

        // Extract visible text and collapse excessive whitespace
        var lines = doc.DocumentNode.InnerText
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(line => System.Net.WebUtility.HtmlDecode(line).Trim())
            .Where(line => line.Length > 0);

        return string.Join(Environment.NewLine, lines);
    }

    private async Task<JobPostingDto?> ParseWithLlmAsync(string jobText, CancellationToken ct)
    {
        // Truncate overly long scraped pages to stay within token limits
        const int maxChars = 15_000;
        if (jobText.Length > maxChars)
        {
            jobText = jobText[..maxChars];
        }

        var prompt = $$"""
            Extract structured job posting details from the text below and return ONLY valid JSON matching this schema:
            {
              "companyName": string | null,
              "companyLocation": string | null,
              "jobTitle": string | null,
              "jobDescription": string | null,
              "employmentType": string | null,
              "workLocation": string | null,
              "workMode": string | null,
              "seniorityLevel": string | null,
              "responsibilities": string[],
              "requiredSkills": string[],
              "preferredSkills": string[],
              "qualifications": string[]
            }

            Job posting text:
            {{jobText}}
            """;

        string jsonResponse = await CallYourLlmAsync(prompt, ct);

        return JsonSerializer.Deserialize<JobPostingDto>(jsonResponse, JsonOptions);
    }

    private async Task<string> CallYourLlmAsync(string prompt, CancellationToken ct)
    {
        var apiKey = _configuration["Llm:ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException("Configure Llm:ApiKey (via user-secrets or environment variables) to enable job posting extraction.");
        }

        var endpoint = _configuration["Llm:Endpoint"] 
            ?? "https://generativelanguage.googleapis.com/v1beta/openai/chat/completions";
        var model = _configuration["Llm:Model"] 
            ?? "gemini-2.5-flash";

        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint)
        {
            Content = JsonContent.Create(new
            {
                model,
                messages = new[]
                {
                    new { role = "system", content = "Extract job posting fields and respond with valid JSON only." },
                    new { role = "user", content = prompt }
                },
                response_format = new { type = "json_object" },
                temperature = 0
            })
        };

        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);

        using var response = await _httpClient.SendAsync(request, ct);
        var responseBody = await response.Content.ReadAsStringAsync(ct);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError("Gemini LLM request failed with status {StatusCode}: {Response}",
                (int)response.StatusCode, responseBody);
            throw new HttpRequestException($"LLM request failed with status {(int)response.StatusCode}.");
        }

        using var document = JsonDocument.Parse(responseBody);
        var content = document.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString();

        if (string.IsNullOrWhiteSpace(content))
        {
            throw new InvalidOperationException("The LLM returned an empty response.");
        }

        // Defensive cleanup in case Gemini wraps the JSON in markdown fences
        content = content.Trim();
        if (content.StartsWith("```"))
        {
            var firstNewLine = content.IndexOf('\n');
            var lastFence = content.LastIndexOf("```", StringComparison.Ordinal);
            if (firstNewLine != -1 && lastFence > firstNewLine)
            {
                content = content[(firstNewLine + 1)..lastFence].Trim();
            }
        }

        return content;
    }
}
