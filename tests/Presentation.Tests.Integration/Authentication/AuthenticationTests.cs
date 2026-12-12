namespace CleanMinimalApi.Presentation.Tests.Integration.Authentication;

using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using Shouldly;
using Xunit;

public class AuthenticationTests : IDisposable
{
    private const string Authority = "https://login.example.com";
    private const string Audience = "https://api.example.com";

    private static readonly SymmetricSecurityKey SigningKey = new(Encoding.UTF8.GetBytes("a-test-signing-key-that-is-long-enough-for-hs256"));

    private readonly MinimalApiApplication application = new(
        settings: new Dictionary<string, string?>
        {
            ["Authentication:Authority"] = Authority,
            ["Authentication:Audience"] = Audience
        },
        configureServices: services => services.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
        {
            options.Configuration = new OpenIdConnectConfiguration { Issuer = Authority };
            options.TokenValidationParameters.IssuerSigningKey = SigningKey;
            options.TokenValidationParameters.ValidIssuer = Authority;
        }));

    [Theory]
    [InlineData("/api/movies")]
    [InlineData("/api/authors")]
    [InlineData("/api/reviews")]
    [InlineData("/api/version")]
    public async Task Get_WithoutToken_ShouldReturn_Unauthorized(string path)
    {
        // Arrange
        using var client = this.application.CreateClient();

        // Act
        using var response = await client.GetAsync(path);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        response.Headers.WwwAuthenticate.ToString().ShouldStartWith("Bearer");
    }

    [Fact]
    public async Task Get_WithWrongAudience_ShouldReturn_Unauthorized()
    {
        // Arrange
        using var client = this.application.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", CreateToken("https://someone-else.example.com"));

        // Act
        using var response = await client.GetAsync("/api/movies");

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [InlineData("/api/movies")]
    [InlineData("/api/authors")]
    [InlineData("/api/reviews")]
    [InlineData("/api/version")]
    public async Task Get_WithToken_ShouldReturn_Ok(string path)
    {
        // Arrange
        using var client = this.application.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", CreateToken(Audience));

        // Act
        using var response = await client.GetAsync(path);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Theory]
    [InlineData("POST", "/api/reviews")]
    [InlineData("PUT", "/api/reviews/b7a2c8f0-5d41-4a53-9e0b-3c1f6d2e8a47")]
    [InlineData("DELETE", "/api/reviews/b7a2c8f0-5d41-4a53-9e0b-3c1f6d2e8a47")]
    public async Task WriteReview_WithoutToken_ShouldReturn_Unauthorized(string method, string path)
    {
        // Arrange
        using var client = this.application.CreateClient();
        using var request = new HttpRequestMessage(new HttpMethod(method), path);

        // Act
        using var response = await client.SendAsync(request);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [InlineData("POST", "/api/reviews")]
    [InlineData("PUT", "/api/reviews/b7a2c8f0-5d41-4a53-9e0b-3c1f6d2e8a47")]
    [InlineData("DELETE", "/api/reviews/b7a2c8f0-5d41-4a53-9e0b-3c1f6d2e8a47")]
    public async Task WriteReview_WithoutWriteScope_ShouldReturn_Forbidden(string method, string path)
    {
        // Arrange
        using var client = this.application.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", CreateToken(Audience));
        using var request = new HttpRequestMessage(new HttpMethod(method), path);

        // Act
        using var response = await client.SendAsync(request);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task DeleteReview_WithAnotherScope_ShouldReturn_Forbidden()
    {
        // Arrange
        using var client = this.application.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", CreateToken(Audience, new Claim("scope", "reviews.read")));
        var reviewId = await GetFirstIdAsync(client, "/api/reviews");

        // Act
        using var response = await client.DeleteAsync($"/api/reviews/{reviewId}");

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Theory]
    [InlineData("scope", "reviews.write")]
    [InlineData("scope", "openid reviews.write")]
    [InlineData("scp", "reviews.write")]
    public async Task DeleteReview_WithWriteScope_ShouldReturn_NoContent(string claim, string value)
    {
        // Arrange
        using var client = this.application.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", CreateToken(Audience, new Claim(claim, value)));
        var reviewId = await GetFirstIdAsync(client, "/api/reviews");

        // Act
        using var response = await client.DeleteAsync($"/api/reviews/{reviewId}");

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task CreateReview_WithWriteScope_ShouldReturn_Created()
    {
        // Arrange
        using var client = this.application.CreateClient();

        // Two scope claims, which the token carries as an array, the way dotnet user-jwts writes them.
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", CreateToken(Audience, new Claim("scope", "openid"), new Claim("scope", "reviews.write")));
        var json = JsonSerializer.Serialize(new
        {
            stars = 5,
            authorId = await GetFirstIdAsync(client, "/api/authors"),
            movieId = await GetFirstIdAsync(client, "/api/movies")
        });
        using var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        using var response = await client.PostAsync("/api/reviews", content);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
    }

    [Fact]
    public async Task UpdateReview_WithWriteScope_ShouldReturn_NoContent()
    {
        // Arrange
        using var client = this.application.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", CreateToken(Audience, new Claim("scope", "reviews.write")));
        var reviewId = await GetFirstIdAsync(client, "/api/reviews");
        using var content = new StringContent(JsonSerializer.Serialize(new { stars = 4 }), Encoding.UTF8, "application/json");

        // Act
        using var response = await client.PutAsync($"/api/reviews/{reviewId}", content);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
    }

    [Theory]
    [InlineData("/health/live")]
    [InlineData("/health/ready")]
    public async Task GetHealth_WithoutToken_ShouldReturn_Ok(string path)
    {
        // Arrange
        using var client = this.application.CreateClient();

        // Act
        using var response = await client.GetAsync(path);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetOpenApiDocument_ShouldDescribe_BearerScheme()
    {
        // Arrange
        using var client = this.application.CreateClient();

        // Act
        using var document = JsonDocument.Parse(await client.GetStringAsync("/openapi/v1.json"));

        // Assert
        var scheme = document.RootElement.GetProperty("components").GetProperty("securitySchemes").GetProperty("Bearer");
        scheme.GetProperty("type").GetString()!.ShouldBe("http");
        scheme.GetProperty("scheme").GetString()!.ShouldBe("bearer");

        var getMovies = document.RootElement.GetProperty("paths").GetProperty("/api/movies").GetProperty("get");
        getMovies.GetProperty("security")[0].TryGetProperty("Bearer", out _).ShouldBeTrue();
        getMovies.GetProperty("responses").TryGetProperty("401", out _).ShouldBeTrue();

        var getVersion = document.RootElement.GetProperty("paths").GetProperty("/api/version").GetProperty("get");
        getVersion.GetProperty("security")[0].TryGetProperty("Bearer", out _).ShouldBeTrue();
        getVersion.GetProperty("responses").TryGetProperty("401", out _).ShouldBeTrue();
    }

    [Fact]
    public async Task GetOpenApiDocument_ShouldDescribe_Forbidden_OnlyOnReviewWrites()
    {
        // Arrange
        using var client = this.application.CreateClient();

        // Act
        using var document = JsonDocument.Parse(await client.GetStringAsync("/openapi/v1.json"));

        // Assert
        var paths = document.RootElement.GetProperty("paths");
        paths.GetProperty("/api/reviews").GetProperty("post").GetProperty("responses").GetProperty("403").GetProperty("description").GetString()!.ShouldContain("reviews.write");
        paths.GetProperty("/api/reviews/{id}").GetProperty("put").GetProperty("responses").TryGetProperty("403", out _).ShouldBeTrue();
        paths.GetProperty("/api/reviews/{id}").GetProperty("delete").GetProperty("responses").TryGetProperty("403", out _).ShouldBeTrue();
        paths.GetProperty("/api/reviews").GetProperty("get").GetProperty("responses").TryGetProperty("403", out _).ShouldBeFalse();
        paths.GetProperty("/api/reviews/{id}").GetProperty("get").GetProperty("responses").TryGetProperty("403", out _).ShouldBeFalse();
    }

    [Fact]
    public async Task GetOpenApiDocument_WithoutAuthentication_ShouldNotDescribe_Security()
    {
        // Arrange
        using var anonymousApplication = new MinimalApiApplication();
        using var client = anonymousApplication.CreateClient();

        // Act
        using var document = JsonDocument.Parse(await client.GetStringAsync("/openapi/v1.json"));

        // Assert
        document.RootElement.GetProperty("components").TryGetProperty("securitySchemes", out _).ShouldBeFalse();
        document.RootElement.GetProperty("paths").GetProperty("/api/movies").GetProperty("get").TryGetProperty("security", out _).ShouldBeFalse();
    }

    public void Dispose()
    {
        this.application.Dispose();
        GC.SuppressFinalize(this);
    }

    private static async Task<Guid> GetFirstIdAsync(HttpClient client, string path)
    {
        using var document = JsonDocument.Parse(await client.GetStringAsync(path));

        return document.RootElement.GetProperty("items")[0].GetProperty("id").GetGuid();
    }

    private static string CreateToken(string audience, params Claim[] scopes)
    {
        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = Authority,
            Audience = audience,
            Subject = new ClaimsIdentity([new Claim("sub", "test-user"), .. scopes]),
            Expires = DateTime.UtcNow.AddMinutes(5),
            SigningCredentials = new SigningCredentials(SigningKey, SecurityAlgorithms.HmacSha256)
        });
    }
}
