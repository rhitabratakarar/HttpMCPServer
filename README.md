# HttpMcpServer

My first HTTP MCP server, built with ASP.NET Core and the .NET Model Context Protocol SDK.

The server exposes these MCP tools:

| Tool | Inputs | Description |
| --- | --- | --- |
| `SayHello` | `name` (string) | Returns a greeting for the supplied name. |
| `SayHelloWorld` | None | Returns `Hello, world!`. |
| `AddTwoNumbers` | `firstNumber`, `secondNumber` (integers) | Returns the sum of two numbers. |

## Requirements

- .NET 11 SDK

## Run the server

From the project directory:

```bash
dotnet run --launch-profile http
```

The HTTP launch profile listens at `http://localhost:5156`. The MCP endpoint is:

```text
http://localhost:5156/mcp
```

To use the HTTPS launch profile instead:

```bash
dotnet run --launch-profile https
```

It listens at `https://localhost:7274` and `http://localhost:5156`; the MCP endpoint is available at `/mcp` on either address.

## Project layout

- `Program.cs` configures the MCP server, enables HTTP transport, discovers tools in the assembly, and maps the `/mcp` endpoint.
- `MyTools.cs` contains the MCP tool implementations.
- `HttpMcpServer.csproj` targets .NET 11 and references `ModelContextProtocol.AspNetCore`.

To add a tool, add a method to a class marked with `[McpServerToolType]` and decorate the method with `[McpServerTool]`. The server discovers tools from the assembly at startup.
