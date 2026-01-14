# MCP Server POC

A proof-of-concept server that enables AI assistants (like ChatGPT, Claude, or other AI tools) to connect to and use custom tools built with .NET.

## What is This?

This project demonstrates how to create a **Model Context Protocol (MCP) server** - essentially a bridge that allows AI assistants to discover and use custom tools you've built. Think of it as a way to give AI assistants access to your own custom functions or APIs.

**In simple terms:** When an AI assistant connects to this server, it can see what tools are available and call them when needed. Currently, it includes a simple "Hello World" tool as an example.

## Why Does This Matter?

- **Extend AI capabilities**: Give AI assistants access to your custom business logic or data
- **Standardized communication**: Uses the Model Context Protocol, a standard way for AI tools to communicate
- **Easy to extend**: Add new tools by creating simple .NET classes
- **Production-ready foundation**: Built on ASP.NET Core, ready to scale

## Quick Start

### What You Need

- **.NET SDK 10.0** or later ([download here](https://dotnet.microsoft.com/download))
- A terminal/command prompt
- (Optional) For testing: `curl` (usually pre-installed on macOS/Linux)

### Running the Server

1. **Open the project folder** in your terminal:
   ```bash
   cd /path/to/McpServerPoc
   ```

2. **Install dependencies** (downloads required packages):
   ```bash
   dotnet restore
   ```

3. **Start the server**:
   ```bash
   cd Api
   dotnet run
   ```

4. **Verify it's working**: The server will start on `http://localhost:5020`. You can check if it's running by opening that URL in a browser, or use the verification script (see Testing section below).

**The MCP endpoint** (where AI assistants connect) is available at: `http://localhost:5020/mcp`

## How AI Assistants Connect

### Overview

AI assistants connect to this server using standard HTTP requests. The server speaks the **Model Context Protocol** (version 2024-11-05), which is a standardized way for AI tools to discover and use available functions.

### Connection Process

When an AI assistant wants to use this server, it follows these steps:

1. **Connect**: Establishes a connection to the server
2. **Discover**: Asks "what tools are available?"
3. **Use**: Calls specific tools when needed

### Connection Details for AI Clients

If you're configuring an AI assistant or MCP client to connect to this server, you'll need:

- **Server URL**: `http://localhost:5020/mcp`
- **Protocol**: HTTP (using JSON-RPC 2.0 format)
- **Protocol Version**: 2024-11-05

The server accepts standard JSON-RPC requests. Most MCP-compatible clients can connect automatically once you provide the server URL.

### Example: What a Client Configuration Looks Like

If your AI assistant supports configuration files, it might look something like this:

```json
{
  "mcpServers": {
    "mcp-server-poc": {
      "url": "http://localhost:5020/mcp",
      "transport": "http"
    }
  }
}
```

## Available Tools

### GetHelloWorldMessage

A simple demonstration tool that shows how tools work.

**What it does**: Takes a message you provide and returns a "Hello World" greeting with your message included.

**Input**: A text message (string)

**Output**: A JSON response with your message formatted as "Hello World! {your message}"

**Example**: If you send "Test Message", you'll get back `{"Message":"Hello World! Test Message"}`

> **Note**: This is a demonstration tool. In a real application, you would replace this with tools that perform actual business functions (like querying databases, calling external APIs, processing data, etc.).

## Testing the Server

### Option 1: Automated Verification Script (Easiest)

The project includes a script that automatically tests everything:

```bash
./verify-mcp-tool.sh
```

This script will:
- ✅ Check if the server is running
- ✅ Test the connection
- ✅ Verify tools are discoverable
- ✅ Test calling a tool

### Option 2: Manual Testing

You can test manually using `curl` commands (see the VERIFY.md file for detailed examples) or use the included HTTP client file (`Api/McpServerPoc.http`) with REST Client extensions in VS Code.

## Project Structure

```
McpServerPoc/
├── Api/                    # Main server application
│   ├── Tools/             # Where custom tools are defined
│   │   └── HelloWorldTool.cs
│   ├── Program.cs         # Server startup and configuration
│   └── appsettings.json   # Configuration settings
├── AcceptanceTests/        # Automated tests
├── verify-mcp-tool.sh     # Testing script
└── README.md              # This file
```

## Adding New Tools (For Developers)

To add a new tool that AI assistants can use:

1. Create a new C# class in the `Api/Tools/` folder
2. Add special attributes to mark it as an MCP tool
3. Write the tool's logic
4. The server automatically discovers and registers it

The tool will immediately be available to any AI assistant that connects to the server.

**Example structure** (simplified):
```csharp
// Create a class with the [McpServerToolType] attribute
// Add methods with [McpServerTool] attribute
// Add descriptions so AI assistants understand what the tool does
```

For detailed implementation examples, see `Api/Tools/HelloWorldTool.cs`.

## Troubleshooting

### Server Won't Start

- **Check .NET version**: Run `dotnet --version` - you need 10.0 or later
- **Port in use**: Make sure nothing else is using port 5020
- **Missing dependencies**: Run `dotnet restore` to download packages

### Can't Connect to Server

- **Is it running?**: Check that you see "Now listening on: http://localhost:5020" in the terminal
- **Correct URL?**: Make sure you're using `http://localhost:5020/mcp` (note the `/mcp` at the end)
- **Network issues**: If testing remotely, ensure the server is accessible on your network

### Tool Not Appearing

- **Check the Tools folder**: Make sure your tool class is in `Api/Tools/`
- **Rebuild**: Run `dotnet build` to ensure changes are compiled
- **Restart server**: Stop and restart the server after adding new tools

## Common Tasks

### Run Tests

```bash
dotnet test
```

### Build the Project

```bash
dotnet build
```

### Check Server Status

Open `http://localhost:5020` in a browser or check the terminal where the server is running.

## Next Steps

- **Add real tools**: Replace the HelloWorld example with tools that perform actual business functions
- **Deploy**: Configure for production deployment (consider security, authentication, etc.)
- **Scale**: Add more tools as needed - the architecture supports unlimited tools
- **Integrate**: Connect your AI assistant of choice to start using the tools

## Additional Resources

- [Model Context Protocol Documentation](https://modelcontextprotocol.io/) - Learn more about the MCP standard
- [ASP.NET Core Documentation](https://learn.microsoft.com/aspnet/core) - .NET web framework documentation

## License

[Add your license information here]
