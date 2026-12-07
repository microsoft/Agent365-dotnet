# Microsoft Agent 365 SDK - Azure AI Foundry Tooling usage guide

This guide adds detail to the [package README](README.md) for `Microsoft.Agents.A365.Tooling.Extensions.AzureAIFoundry`, which adds Agent 365 MCP (Model Context Protocol) servers to Azure AI Foundry persistent agents as MCP tool definitions and tool resources. The package's namespaces are `Microsoft.Agents.A365.Tooling.Extensions.AzureFoundry.*`.

Version 3.0.0 and later target `net10.0` only.

## Service registration

`AddMcpServices()` registers `IMcpToolServerConfigurationService` and `IMcpToolRegistrationService` as scoped services. They also need logging, `IConfiguration`, and `IHttpClientFactory`. ASP.NET Core hosts provide logging and configuration; register the HTTP client factory yourself:

```csharp
using Microsoft.Agents.A365.Tooling.Extensions.AzureFoundry.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient();
builder.Services.AddMcpServices();
```

In a generic host or console app, also add logging and register `IConfiguration` if your host doesn't provide them.

Register a `PersistentAgentsClient` for your Azure AI Foundry project too, for example from `Azure.AI.Agents.Persistent` with a `TokenCredential` from `Azure.Identity`.

## Methods

| Method | What it does |
|---|---|
| `AddToolServersToAgentAsync(agentClient, userAuthorization, authHandlerName, turnContext, authToken)` | Updates the persistent agent identified by `turnContext.Activity.Recipient.AgenticAppId`. Acquires MCP server tokens from environment variables, then through the agentic flow. |
| `AddToolServersToAgent(agentClient, agentInstanceId, userAuthorization, turnContext, authToken)` | Synchronous. Outside `Development`, pass a valid gateway `authToken`; this method does not acquire it from `userAuthorization`. If discovery fails, the update sends an empty tool list and clears the agent's tools. Server authentication uses configuration tokens only. |
| `GetMcpToolDefinitionsAndResourcesAsync(agentInstanceId, authToken, turnContext)` | Returns the MCP tool definitions and tool resources without updating an agent. Uses only environment variable tokens. |

Each MCP tool definition uses the MCP server name without a leading `mcp_` as its server label. Each tool resource sets the `Authorization` and `User-Agent` headers that Azure AI Foundry sends to the server, and doesn't require approval for tool calls.

## MCP tool lifetime

Azure AI Foundry calls the MCP servers itself, using the headers in the agent's MCP tool resources. The extension connects to the MCP servers only to find the ones that respond, and disposes the MCP clients it creates once the tool definitions and resources are built. You don't need to dispose anything.

- Both update helpers replace the agent's entire tool list with the discovered MCP definitions. They do not keep existing non-MCP tools.
- When no MCP servers are found, the helpers send `"tools": []` and `"tool_resources": { "mcp": [] }`, clearing all tools and the previous MCP resources and headers.
- `GetMcpToolDefinitionsAndResourcesAsync` returns `null` tool resources when no MCP servers are found. If you update an existing agent with the result, send an empty MCP resource list instead:

```csharp
var (toolDefinitions, toolResources) = await toolService.GetMcpToolDefinitionsAndResourcesAsync(agentId, authToken, turnContext);

if (toolResources is null)
{
    toolResources = new ToolResources();
    toolResources.Mcp.Clear(); // Sent as "mcp": [] instead of being left out.
}

// Include every non-MCP tool you want to keep; this example keeps code interpreter.
List<ToolDefinition> tools = [new CodeInterpreterToolDefinition(), .. toolDefinitions];
await agentClient.Administration.UpdateAgentAsync(agentId, tools: tools, toolResources: toolResources);
```

Preserve any resources needed by your non-MCP tools as well. The MCP tool resources carry the tokens acquired by the call that built them, so update the agent before the runs that use its MCP tools.

## Threat protection

`SendChatHistoryAsync` forwards persistent thread messages to the Agent 365 real-time threat-protection endpoint, keeping each message's `CreatedAt` time. Pass the messages, or a `PersistentAgentsClient` and a thread ID to read them from. HTTP failures are logged and returned as a failed `OperationResult` instead of being thrown:

```csharp
OperationResult result = await toolService.SendChatHistoryAsync(agentClient, threadId, turnContext, cancellationToken);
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
| Discovery failed and an update cleared the agent's tools | Check the gateway discovery logs and token before retrying. Outside `Development`, the synchronous update requires an explicit `authToken`; the async update can acquire one with `userAuthorization` and `authHandlerName`. `BEARER_TOKEN` does not authenticate gateway discovery. |
| Discovery succeeded but servers were skipped for lack of a token | Set `BEARER_TOKEN_<SERVERNAME>` or `BEARER_TOKEN` for server access. The async update can also use agentic authorization; the synchronous update cannot. |
| `Unable to resolve service for type 'System.Net.Http.IHttpClientFactory'` | Call `services.AddHttpClient()`. |
| `ToolingManifest.json not found` in the logs | In `Development`, the manifest isn't in the output directory. |
| A server's tools are missing | Its tools couldn't be listed. The error is logged with the server name and URL, and the other servers' tools are still returned. |

The services log through `Microsoft.Extensions.Logging`. Set the `Microsoft.Agents.A365` categories to `Information` or `Debug` to see server discovery, token acquisition, and tool listing.

## More information

- [Package README](README.md)
- [Release notes](CHANGELOG.md)
- [Microsoft Agent 365 tooling documentation](https://learn.microsoft.com/microsoft-agent-365/developer/tooling?tabs=dotnet)
- [Support](../../../../SUPPORT.md)
