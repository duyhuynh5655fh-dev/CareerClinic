using System.Net;
using System.Text.Json;
using CareerClinic.Models;
using CareerClinic.Services.JobApplication.Extraction;
using CareerClinic.Tests.Helpers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace CareerClinic.Tests;

public class JobExtractionServiceTests
{
    private static IConfiguration CreateConfig(string? apiKey = "test-api-key")
    {
        var dict = new Dictionary<string, string?>
        {
            ["Llm:ApiKey"] = apiKey,
            ["Llm:Endpoint"] = "https://mock-llm.local/v1/chat/completions",
            ["Llm:Model"] = "gemini-2.5-flash"
        };

        return new ConfigurationBuilder()
            .AddInMemoryCollection(dict)
            .Build();
    }

    private static string WrapAsOpenAiResponse(string content)
    {
        var payload = new
        {
            choices = new[]
            {
                new
                {
                    message = new { content }
                }
            }
        };
        return JsonSerializer.Serialize(payload);
    }

    [Fact]
    public async Task ExtractJobPostingAsync_NoTextAndNoUrl_ThrowsArgumentException()
    {
        var handler = new FakeHttpMessageHandler(_ => throw new InvalidOperationException("Should not be called"));
        var service = new JobExtractionService(
            new HttpClient(handler),
            NullLogger<JobExtractionService>.Instance,
            CreateConfig());

        var request = new JobPostingExtractionRequest { JdText = "   ", JdUrl = null };

        await Assert.ThrowsAsync<ArgumentException>(() => service.ExtractJobPostingAsync(request));
    }

    [Theory]
    [InlineData("not-a-url")]
    [InlineData("ftp://example.com/job")]
    [InlineData("file:///etc/passwd")]
    public async Task ExtractJobPostingAsync_InvalidUrl_ThrowsArgumentException(string invalidUrl)
    {
        var handler = new FakeHttpMessageHandler(_ => throw new InvalidOperationException("Should not be called"));
        var service = new JobExtractionService(
            new HttpClient(handler),
            NullLogger<JobExtractionService>.Instance,
            CreateConfig());

        var request = new JobPostingExtractionRequest { JdUrl = invalidUrl };

        await Assert.ThrowsAsync<ArgumentException>(() => service.ExtractJobPostingAsync(request));
    }

    [Fact]
    public async Task ExtractJobPostingAsync_WithJdText_ParsesDtoCorrectly()
    {
        var llmDtoJson = """
        {
          "companyName": "Acme GmbH",
          "jobTitle": "Backend Developer",
          "requiredSkills": ["C#", ".NET 8"],
          "preferredSkills": ["Docker"],
          "responsibilities": ["Build APIs"],
          "qualifications": ["B.Sc. CS"]
        }
        """;

        var handler = new FakeHttpMessageHandler(req =>
        {
            Assert.Equal("https://mock-llm.local/v1/chat/completions", req.RequestUri?.ToString());
            Assert.Equal("Bearer", req.Headers.Authorization?.Scheme);
            Assert.Equal("test-api-key", req.Headers.Authorization?.Parameter);
            return FakeHttpMessageHandler.JsonResponse(WrapAsOpenAiResponse(llmDtoJson));
        });

        var service = new JobExtractionService(
            new HttpClient(handler),
            NullLogger<JobExtractionService>.Instance,
            CreateConfig());

        var result = await service.ExtractJobPostingAsync(new JobPostingExtractionRequest
        {
            JdText = "We are hiring a Backend Developer at Acme GmbH."
        });

        Assert.NotNull(result);
        Assert.Equal("Acme GmbH", result.CompanyName);
        Assert.Equal("Backend Developer", result.JobTitle);
        Assert.Equal(["C#", ".NET 8"], result.RequiredSkills);
    }

    [Fact]
    public async Task ExtractJobPostingAsync_WithMarkdownFencedJson_StripsFencesAndParses()
    {
        var fencedContent = """
        ```json
        {
          "companyName": "Fenced AG",
          "jobTitle": "QA Engineer"
        }
        ```
        """;

        var handler = new FakeHttpMessageHandler(_ =>
            FakeHttpMessageHandler.JsonResponse(WrapAsOpenAiResponse(fencedContent)));

        var service = new JobExtractionService(
            new HttpClient(handler),
            NullLogger<JobExtractionService>.Instance,
            CreateConfig());

        var result = await service.ExtractJobPostingAsync(new JobPostingExtractionRequest
        {
            JdText = "QA Engineer at Fenced AG"
        });

        Assert.NotNull(result);
        Assert.Equal("Fenced AG", result.CompanyName);
        Assert.Equal("QA Engineer", result.JobTitle);
    }

    [Fact]
    public async Task ExtractJobPostingAsync_WithUrl_StripsNoiseTagsBeforeSendingToLlm()
    {
        var html = """
        <html>
          <head><style>.hide { display: none; }</style></head>
          <body>
            <nav>Home | Login</nav>
            <script>alert('noise');</script>
            <h1>Senior .NET Engineer</h1>
            <p>Join CareerClinic in Aachen.</p>
            <footer>Copyright 2027</footer>
          </body>
        </html>
        """;

        var handler = new FakeHttpMessageHandler(req =>
        {
            if (req.RequestUri?.Host == "jobs.example.com")
            {
                return FakeHttpMessageHandler.HtmlResponse(html);
            }

            return FakeHttpMessageHandler.JsonResponse(
                WrapAsOpenAiResponse("""{"jobTitle": "Senior .NET Engineer"}"""));
        });

        var service = new JobExtractionService(
            new HttpClient(handler),
            NullLogger<JobExtractionService>.Instance,
            CreateConfig());

        var result = await service.ExtractJobPostingAsync(new JobPostingExtractionRequest
        {
            JdUrl = "https://jobs.example.com/posting/123"
        });

        Assert.NotNull(result);
        Assert.Equal("Senior .NET Engineer", result.JobTitle);

        // Prüfen, dass 2 Requests abgesetzt wurden (1x Crawl, 1x LLM)
        Assert.Equal(2, handler.SentRequests.Count);

        // Prüfen, dass der gesendete LLM-Prompt den echten Text enthält, aber keinen Noise-Text
        var llmBody = handler.RequestBodies[1];
        Assert.NotNull(llmBody);
        Assert.Contains("Senior .NET Engineer", llmBody);
        Assert.DoesNotContain("alert('noise')", llmBody);
        Assert.DoesNotContain("Home | Login", llmBody);
        Assert.DoesNotContain("Copyright 2027", llmBody);
    }

    [Fact]
    public async Task ExtractJobPostingAsync_MissingApiKey_ThrowsInvalidOperationException()
    {
        var handler = new FakeHttpMessageHandler(_ =>
            throw new InvalidOperationException("Should not be called"));

        var service = new JobExtractionService(
            new HttpClient(handler),
            NullLogger<JobExtractionService>.Instance,
            CreateConfig(apiKey: null));

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.ExtractJobPostingAsync(new JobPostingExtractionRequest { JdText = "Some job text" }));
    }

    [Fact]
    public async Task ExtractJobPostingAsync_LlmReturnsServerError_ThrowsHttpRequestException()
    {
        var handler = new FakeHttpMessageHandler(_ =>
            FakeHttpMessageHandler.JsonResponse("""{"error":"rate_limit"}""", HttpStatusCode.TooManyRequests));

        var service = new JobExtractionService(
            new HttpClient(handler),
            NullLogger<JobExtractionService>.Instance,
            CreateConfig());

        await Assert.ThrowsAsync<HttpRequestException>(() =>
            service.ExtractJobPostingAsync(new JobPostingExtractionRequest { JdText = "Some job text" }));
    }
}