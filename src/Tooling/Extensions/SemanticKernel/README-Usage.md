# Microsoft Agent 365 SDK - Semantic Kernel Tooling usage guide

This guide adds detail to the [package README](README.md) for `Microsoft.Agents.A365.Tooling.Extensions.SemanticKernel`, which adds Agent 365 MCP (Model Context Protocol) tools to a Semantic Kernel `Kernel` as plugins, one plugin per MCP server.

Version 3.0.0 and later target `net10.0` only.

## Service registration

The Semantic Kernel extension's `AddMcpServices()` calls `AddHttpClient()` and registers `IMcpToolServerConfigurationService` and `IMcpToolRegistrationService` as scoped services. ASP.NET Core hosts already provide logging and `IConfiguration`:

```csharp
using Microsoft.Agents.A365.Tooling.Extensions.SemanticKernel.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMcpServices();
```

In a generic host or console app, also add logging and register `IConfiguration` if your host doesn't provide them.

## MCP tool lifetime

Each MCP plugin calls its server through an MCP client that sends the request headers, including the `Authorization` token, of the call that registered it. Register MCP tools for each turn on a kernel used for that turn only, such as a `Kernel.Clone()` copy of a base kernel, and call `RemoveToolServersAsync` on that kernel when the turn ends:

```csharp
Kernel kernel = baseKernel.Clone();
try
{
    await toolService.AddToolServersToAgentAsync(kernel, UserAuthorization, "agentic", turnContext);

    // Run the turn with this kernel.
}
finally
{
    // Removes the MCP plugins and disposes their MCP clients, which ends their MCP sessions and closes their connections.
    await toolService.RemoveToolServersAsync(kernel);
}
```

| Behavior | Details |
|---|---|
| Repeated registration | `AddToolServersToAgentAsync` first removes the MCP plugins that an earlier call added, including plugins carried over by `Kernel.Clone()`, and disposes the MCP clients of the plugins that an earlier call added to the same kernel. Plugins that you added yourself are kept. |
| Cloned kernels | A `Kernel.Clone()` copy shares the original kernel's MCP plugins. Removing them from the copy doesn't dispose their MCP clients; only the kernel that added them does. A copy can use shared plugins only until the original kernel registers again or calls `RemoveToolServersAsync`. |
| Concurrency | Turns that run concurrently must each use their own kernel. A second `AddToolServersToAgentAsync` or `RemoveToolServersAsync` call for a kernel that already has one in progress throws `InvalidOperationException`. |
| Name conflicts | If a plugin that you added has the same name as an MCP server, `AddToolServersToAgentAsync` throws `ArgumentException`, after it removes the plugins it added and disposes their MCP clients. |
| Long names | MCP tools whose name, combined with the MCP server name and a separator, is longer than 64 characters are left out. |
| Copied functions | Use MCP functions only through the plugins that the service adds. Copies in other plugins or kernels keep the MCP client of the call that created them, and fail once it's disposed. |

If you skip `RemoveToolServersAsync`, nothing else removes the plugins from a discarded kernel, and their MCP clients keep their connections and MCP sessions open.

## Threat protection

`SendChatHistoryAsync` forwards a `ChatHistory` to the Agent 365 real-time threat-protection endpoint. `ChatHistory` messages don't have timestamps, so each message is sent with the current UTC time. HTTP failures are logged and returned as a failed `OperationResult` instead of being thrown:

```csharp
OperationResult result = await toolService.SendChatHistoryAsync(turnContext, chatHistory, cancellationToken);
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
| No MCP tools are returned | No token was found for the servers. Pass `UserAuthorization` and the auth handler name, or set `BEARER_TOKEN_<SERVERNAME>` / `BEARER_TOKEN`. Servers without a token are skipped and logged as warnings. |
| `Unable to resolve service for type 'System.Net.Http.IHttpClientFactory'` | Use the Semantic Kernel extension's `AddMcpServices()`. If you register the services manually instead, call `AddHttpClient()` too. |
| `ToolingManifest.json not found` in the logs | In `Development`, the manifest isn't in the output directory. |
| `InvalidOperationException` about a call in progress | Two turns used the same kernel at the same time. Give each turn its own `Kernel.Clone()` copy. |
| A server's tools are missing | Its tools couldn't be listed. The error is logged with the server name and URL, and the other servers' tools are still returned. |

The services log through `Microsoft.Extensions.Logging`. Set the `Microsoft.Agents.A365` categories to `Information` or `Debug` to see server discovery, token acquisition, and tool listing.

## More information

- [Package README](README.md)
- [Release notes](CHANGELOG.md)
- [Microsoft Agent 365 tooling documentation](https://learn.microsoft.com/microsoft-agent-365/developer/tooling?tabs=dotnet)
- [Support](../../../../SUPPORT.md)
