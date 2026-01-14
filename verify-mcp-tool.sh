#!/bin/bash

# Simple verification script for MCP tool
# This script tests that the GetHelloWorldMessage tool is available and working

SERVER_URL="${1:-http://localhost:5020/mcp}"

echo "🔍 Verifying MCP tool at: $SERVER_URL"
echo ""

# Test 1: Check if server is running
echo "1. Checking if server is running..."
if curl -s -f "$SERVER_URL" > /dev/null 2>&1; then
    echo "   ✅ Server is responding"
else
    echo "   ❌ Server is not responding. Make sure the server is running:"
    echo "      cd Api && dotnet run"
    exit 1
fi
echo ""

# Test 2: Initialize MCP connection (JSON-RPC 2.0)
echo "2. Initializing MCP connection..."
INIT_RESPONSE=$(curl -s -X POST "$SERVER_URL" \
    -H "Content-Type: application/json" \
    -d '{
        "jsonrpc": "2.0",
        "id": 1,
        "method": "initialize",
        "params": {
            "protocolVersion": "2024-11-05",
            "capabilities": {},
            "clientInfo": {
                "name": "verification-script",
                "version": "1.0.0"
            }
        }
    }')

if echo "$INIT_RESPONSE" | grep -q "result"; then
    echo "   ✅ MCP connection initialized"
else
    echo "   ⚠️  Initialize response: $INIT_RESPONSE"
fi
echo ""

# Test 3: List tools
echo "3. Listing available tools..."
TOOLS_RESPONSE=$(curl -s -X POST "$SERVER_URL" \
    -H "Content-Type: application/json" \
    -d '{
        "jsonrpc": "2.0",
        "id": 2,
        "method": "tools/list"
    }')

if echo "$TOOLS_RESPONSE" | grep -q "GetHelloWorldMessage"; then
    echo "   ✅ GetHelloWorldMessage tool found!"
    echo "$TOOLS_RESPONSE" | grep -o '"name":"[^"]*"' | sed 's/"name":"/      - /' | sed 's/"$//'
else
    echo "   ❌ GetHelloWorldMessage tool not found"
    echo "   Response: $TOOLS_RESPONSE"
    exit 1
fi
echo ""

# Test 4: Call the tool
echo "4. Testing GetHelloWorldMessage tool..."
CALL_RESPONSE=$(curl -s -X POST "$SERVER_URL" \
    -H "Content-Type: application/json" \
    -d '{
        "jsonrpc": "2.0",
        "id": 3,
        "method": "tools/call",
        "params": {
            "name": "GetHelloWorldMessage",
            "arguments": {
                "message": "Verification Test"
            }
        }
    }')

if echo "$CALL_RESPONSE" | grep -q "Hello World"; then
    echo "   ✅ Tool executed successfully!"
    echo "   Response: $CALL_RESPONSE" | grep -o '"text":"[^"]*"' | sed 's/"text":"/      /' | sed 's/"$//'
else
    echo "   ❌ Tool execution failed or unexpected response"
    echo "   Response: $CALL_RESPONSE"
    exit 1
fi
echo ""

echo "✅ All verification tests passed! The MCP tool is working correctly."
