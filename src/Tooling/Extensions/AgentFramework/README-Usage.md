# Microsoft Agent 365 SDK - Agent Framework Tooling usage guide

This guide adds detail to the [package README](README.md) for `Microsoft.Agents.A365.Tooling.Extensions.AgentFramework`, which adds Agent 365 MCP (Model Context Protocol) tools to Microsoft Agent Framework agents built with `Microsoft.Extensions.AI` and `Microsoft.Agents.AI`.

Version 3.0.0 and later target `net10.0` only.

## Service registration

`AddMcpServices()` registers `IMcpToolServerConfigurationService` and `IMcpToolRegistrationService` as scoped services. They also need logging, `IConfiguration`, and `IHttpClientFactory`. ASP.NET Core hosts provide logging and configuration; register the HTTP client factory yourself:

```csharp
using Microsoft.Agents.A365.Tooling.Extensions.AgentFramework.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient();
builder.Services.AddMcpServices();
```

In a generic host or console app, also add logging and register `IConfiguration` if your host doesn't provide them.

## MCP tool lifetime

Each MCP tool calls its server through an MCP client that sends the request headers, including the `Authorization` token, of the call that created it. So:

- Get MCP tools for each turn with `GetMcpToolSetAsync`, and don't cache them across turns, users, or agent identities.
- Dispose the `McpToolSet` when the turn ends with `await using`. Disposing it ends the MCP sessions, closes the connections, and disposes the `HttpClient` instances. Tools from a disposed tool set can't be invoked.
- `AddToolServersToAgent` and `GetMcpToolsAsync` don't dispose the MCP clients they create. Use them only when you manage connection lifetime another way.

```csharp
await using var mcpTools = await toolService.GetMcpToolSetAsync(
    agentUserId: turnContext.Activity.Recipient.AgenticAppId,
    userAuthorization: UserAuthorization,
    authHandlerName: "agentic",
    turnContext: turnContext,
    cancellationToken: cancellationToken);

// Combine your own tools with the MCP tools. AIAgent is immutable, so create the agent for this turn.
var tools = new List<AITool> { AIFunctionFactory.Create((string city) => $"Sunny in {city}", "get_weather") };
tools.AddRange(mcpTools);

AIAgent agent = chatClient.AsAIAgent(instructions: "You are a helpful assistant.", tools: tools);
var response = await agent.RunAsync(turnContext.Activity.Text, cancellationToken: cancellationToken);
```

`McpToolSet.ToolsByServer` groups the tools by MCP server name, and `McpToolSet.Servers` lists every server that was found, including servers whose tools couldn't be listed.

## Threat protection

`SendChatHistoryAsync` forwards the conversation to the Agent 365 real-time threat-protection endpoint. Messages are sent in the order you pass them, and empty collections are sent too. HTTP failures are logged and returned as a failed `OperationResult` instead of being thrown:

```csharp
OperationResult result = await toolService.SendChatHistoryAsync(chatMessages, turnContext, cancellationToken);
if (!result.Succeeded)
{
    logger.LogWarning("Chat history wasn't sent.");
}
```

## Local development with ToolingManifest.json

When `ASPNETCORE_ENVIRONMENT` or `DOTNET_ENVIRONMENT` is `Development`, MCP servers are read from a `ToolingManifest.json` file instead of the Tooling Gateway, and TLS certificate validation is skipped for MCP server connections. Never use `Development` in production.

The file is looked up in the application's base directory, then the current directory, then the entry assembly's directory. Set it to copy to the output directory:

```json
{
  "mcpServers": [
    { "mcpServerName": "mcp_MailTools" },
    { "mcpServerName": "mcp_CalendarTools", "url": "https://localhost:5001/mcp" }
  ]
}
```

| Field | Purpose |
|---|---|
| `mcpServerName` (or `mcpServerUniqueName`) | Required. The MCP server name. When both are set, `mcpServerName` is used. |
| `url` | Optional. The server's URL. When it's left out, the URL is `{base}/agents/servers/{mcpServerName}`, where `{base}` is `MCP_PLATFORM_ENDPOINT` or `https://agent365.svc.cloud.microsoft`. |
| `audience`, `scope` | Optional. Identify a V2 server, which gets an audience-scoped token through the agentic flow. |
| `id`, `publisher` | Optional server metadata. |

In this mode, tokens usually come from the `BEARER_TOKEN_<SERVERNAME>` or `BEARER_TOKEN` environment variables. The server name is uppercased and hyphens are replaced with underscores, so `mcp_MailTools` uses `BEARER_TOKEN_MCP_MAILTOOLS`.

## Troubleshooting

| Symptom | Cause and fix |
|---|---|
| No MCP tools; the logs report a gateway discovery failure | Outside `Development`, check the tooling-gateway `authToken`. `AddToolServersToAgent` requires you to pass it explicitly; a rejected discovery request can leave the agent with only its initial tools. `GetMcpToolsAsync` and `GetMcpToolSetAsync` can acquire it when both authorization arguments are supplied. |
| Discovery succeeded but servers were skipped for lack of a token | Supply `UserAuthorization` and the auth handler name, or set `BEARER_TOKEN_<SERVERNAME>` / `BEARER_TOKEN` for server access. These tokens do not authenticate the gateway discovery request. |
| `Unable to resolve service for type 'System.Net.Http.IHttpClientFactory'` | Call `services.AddHttpClient()`. |
| `NU1605: Detected package downgrade: Microsoft.Extensions.AI` with `2.0.0` or `3.0.0-preview.1` | If you must stay on one of those versions, reference `Microsoft.Extensions.AI` 10.4.0 directly. Builds that include the [dependency fix](https://github.com/microsoft/Agent365-dotnet/pull/283) don't require this workaround. |
| `ToolingManifest.json not found` in the logs | In `Development`, the manifest isn't in the output directory. |
| A server's tools are missing | Its tools couldn't be listed. The error is logged with the server name and URL, and the other servers' tools are still returned. |

The services log through `Microsoft.Extensions.Logging`. Set the `Microsoft.Agents.A365` categories to `Information` or `Debug` to see server discovery, token acquisition, and tool listing.

## More information

- [Package README](README.md)
- [Release notes](CHANGELOG.md)
- [Microsoft Agent 365 tooling documentation](https://learn.microsoft.com/microsoft-agent-365/developer/tooling?tabs=dotnet)
- [Support](../../../../SUPPORT.md)
