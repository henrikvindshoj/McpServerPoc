# Verifying the MCP Tool

This guide explains how to verify that the `GetHelloWorldMessage` MCP tool is working correctly.

## Prerequisites

1. The API server must be running
2. You need `curl` installed (usually pre-installed on macOS/Linux)

## Quick Verification

### Option 1: Using the Verification Script (Recommended)

1. Start the server in one terminal:
   ```bash
   cd Api
   dotnet run
   ```

2. In another terminal, run the verification script:
   ```bash
   ./verify-mcp-tool.sh
   ```

   Or specify a custom server URL:
   ```bash
   ./verify-mcp-tool.sh http://localhost:5020/mcp
   ```

The script will:
- ✅ Check if the server is running
- ✅ Initialize the MCP connection
- ✅ List all available tools
- ✅ Verify `GetHelloWorldMessage` is present
- ✅ Test calling the tool with a sample message

### Option 2: Manual Verification with curl

1. Start the server:
   ```bash
   cd Api
   dotnet run
   ```

2. List available tools:
   ```bash
   curl -X POST http://localhost:5020/mcp \
     -H "Content-Type: application/json" \
     -d '{
       "jsonrpc": "2.0",
       "id": 1,
       "method": "tools/list"
     }'
   ```

   You should see `GetHelloWorldMessage` in the response.

3. Call the tool:
   ```bash
   curl -X POST http://localhost:5020/mcp \
     -H "Content-Type: application/json" \
     -d '{
       "jsonrpc": "2.0",
       "id": 2,
       "method": "tools/call",
       "params": {
         "name": "GetHelloWorldMessage",
         "arguments": {
           "message": "Test Message"
         }
       }
     }'
   ```

   You should see a response containing `"Hello World! Test Message"`.

### Option 3: Using HTTP Client (REST Client extension)

You can also use the `.http` file in the `Api` folder with a REST client extension (like REST Client for VS Code) to test the endpoints.

## Expected Results

When verification succeeds, you should see:

1. **Tool Discovery**: The `GetHelloWorldMessage` tool appears in the tools list
2. **Tool Execution**: Calling the tool with a message returns a JSON response like:
   ```json
   {
     "Message": "Hello World! Your Message Here"
   }
   ```

## Troubleshooting

- **Server not responding**: Make sure the server is running on the expected port (default: 5020)
- **Tool not found**: Verify that `HelloWorldTool.cs` is in the `Api/Tools/` directory and the project builds successfully
- **Connection errors**: Check that the MCP endpoint is mapped correctly at `/mcp` in `Program.cs`
