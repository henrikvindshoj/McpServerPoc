using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Text.Json;

[McpServerToolType]
public class HelloWorldTool()
{
    [McpServerTool(Name = "GetHelloWorldMessage")]
    [Description("Take a message as input and return it as a Hello World test message")]
    public async Task<string> HelloWorld(string message, CancellationToken cancellationToken)
    {
        var helloWorldResponse = new
        {
            Message = $"Hello World! {message}"
        };

        return JsonSerializer.Serialize(helloWorldResponse);
    }
}