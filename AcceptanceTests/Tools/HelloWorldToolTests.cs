using ModelContextProtocol.Client;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using System.Text.Json;

namespace AcceptanceTests.Tools;

public class HelloWorldToolTests : IClassFixture<TestServerFixture>
{
    private readonly TestServerFixture _fixture;

    public HelloWorldToolTests(TestServerFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task GetHelloWorldMessage_ShouldBeDiscoverable()
    {
        // Arrange
        var client = await _fixture.CreateMcpClientAsync();

        // Act
        var tools = await client.ListToolsAsync();

        // Assert
        Assert.NotNull(tools);
        var helloWorldTool = tools.FirstOrDefault(t => t.Name == "GetHelloWorldMessage");
        Assert.NotNull(helloWorldTool);
        Assert.Equal("GetHelloWorldMessage", helloWorldTool.Name);
        Assert.Contains("Hello World", helloWorldTool.Description ?? "");
    }

    [Fact]
    public async Task GetHelloWorldMessage_ShouldExecuteSuccessfully()
    {
        // Arrange
        var client = await _fixture.CreateMcpClientAsync();
        var testMessage = "Acceptance Test Message";

        // Act
        var result = await client.CallToolAsync(
            "GetHelloWorldMessage",
            new Dictionary<string, object?>
            {
                ["message"] = testMessage
            },
            cancellationToken: CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.Content);
        Assert.NotEmpty(result.Content);

        var textContent = result.Content.FirstOrDefault(c => c.Type == "text");
        Assert.NotNull(textContent);
        
        // Get text from content - ContentBlock has different properties based on type
        // For text type, we need to access it properly
        string text;
        if (textContent is ModelContextProtocol.Protocol.TextContentBlock textBlock)
        {
            text = textBlock.Text;
        }
        else
        {
            // Fallback: try to get text via reflection or ToString
            text = textContent.ToString() ?? "";
        }
        Assert.NotNull(text);
        Assert.NotEmpty(text);

        // Verify the response contains the expected message
        var responseJson = JsonSerializer.Deserialize<JsonElement>(text);
        Assert.True(responseJson.TryGetProperty("Message", out var messageProperty));
        var message = messageProperty.GetString();
        Assert.NotNull(message);
        Assert.Contains("Hello World!", message);
        Assert.Contains(testMessage, message);
    }

    [Fact]
    public async Task GetHelloWorldMessage_ShouldReturnValidJson()
    {
        // Arrange
        var client = await _fixture.CreateMcpClientAsync();
        var testMessage = "JSON Test";

        // Act
        var result = await client.CallToolAsync(
            "GetHelloWorldMessage",
            new Dictionary<string, object?>
            {
                ["message"] = testMessage
            },
            cancellationToken: CancellationToken.None);

        // Assert
        var textContent = result.Content.FirstOrDefault(c => c.Type == "text");
        Assert.NotNull(textContent);
        
        string text;
        if (textContent is ModelContextProtocol.Protocol.TextContentBlock textBlock)
        {
            text = textBlock.Text;
        }
        else
        {
            text = textContent.ToString() ?? "";
        }
        Assert.NotNull(text);
        Assert.NotEmpty(text);

        // Verify it's valid JSON
        var jsonDocument = JsonDocument.Parse(text);
        Assert.True(jsonDocument.RootElement.TryGetProperty("Message", out _));
    }
}

public class TestServerFixture : IDisposable
{
    private TestServer? _testServer;
    private HttpClient? _httpClient;

    public async Task<McpClient> CreateMcpClientAsync()
    {
        if (_testServer == null)
        {
            var builder = WebApplication.CreateBuilder();
            builder.WebHost.UseTestServer();

            // Configure services
            builder.Services.AddOpenApi();
            
            // Get the Api assembly to scan for tools
            var apiAssembly = Assembly.LoadFrom(
                Path.Combine(AppContext.BaseDirectory, "Api.dll"));
            
            builder.Services
                .AddMcpServer()
                .WithHttpTransport()
                .WithToolsFromAssembly(apiAssembly)
                .WithResourcesFromAssembly(apiAssembly);

            var app = builder.Build();

            // Configure pipeline
            app.MapOpenApi();

            app.MapMcp("/mcp");

            await app.StartAsync();

            _testServer = app.GetTestServer();
            _httpClient = _testServer.CreateClient();
        }

        // Create MCP client with HTTP transport
        // TestServer creates a client with BaseAddress, but we need to ensure it's set
        var baseUrl = _httpClient!.BaseAddress;
        if (baseUrl == null)
        {
            baseUrl = new Uri("http://localhost/");
            _httpClient.BaseAddress = baseUrl;
        }
        var mcpUrl = new Uri(baseUrl, "mcp");

        var transportOptions = new HttpClientTransportOptions
        {
            Endpoint = mcpUrl
        };

        var transport = new HttpClientTransport(transportOptions, _httpClient);
        var client = await McpClient.CreateAsync(transport);

        return client;
    }

    public void Dispose()
    {
        _httpClient?.Dispose();
        _testServer?.Dispose();
    }
}
