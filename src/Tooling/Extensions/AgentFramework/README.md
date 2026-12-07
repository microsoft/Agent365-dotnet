# Microsoft.Agents.A365.Tooling.Extensions.AgentFramework

Microsoft Agent Framework integration for the Microsoft Agent 365 Tooling SDK. Provides MCP (Model Context Protocol) tool server discovery and registration for agents built with `Microsoft.Extensions.AI` and `Microsoft.Agents.AI`.

## Requirements

- .NET 10. Starting with 3.0.0, this package targets `net10.0` only, so applications must target `net10.0` or later and run on the .NET 10 runtime.

## Installation

Replace `VERSION` with the v3 version you want. The `3.0.0-preview.1` package predates the `GetMcpToolSetAsync` example below.

```bash
dotnet add package Microsoft.Agents.A365.Tooling.Extensions.AgentFramework --version VERSION
```

The v3 source references `Microsoft.Extensions.AI` 10.4.0 directly; applications don't need a separate reference. If you're pinned to `2.0.0` or `3.0.0-preview.1` and restore fails with `NU1605`, add a direct `Microsoft.Extensions.AI` 10.4.0 reference as a workaround for those older packages.

## Key Features

- **MCP tool discovery** — queries the Agent 365 Tooling Gateway and connects to configured MCP servers
- **`GetMcpToolSetAsync`** — returns the current turn's MCP tools together with the MCP clients that serve them, as a disposable `McpToolSet` that enumerates the tools as `AITool` instances
- **`AddToolServersToAgent`** — builds an `AIAgent` with MCP tools loaded alongside any existing tools; its MCP clients aren't disposed
- **`GetMcpToolsAsync`** — returns discovered MCP tools as `IList<AITool>` for manual agent wiring; their MCP clients aren't disposed
- **`SendChatHistoryAsync`** — forwards conversation history to the real-time threat-protection endpoint
- **V1/V2 per-audience token support** — V1 servers share the ATG token; V2 servers (distinct `audience`) receive audience-scoped OBO tokens automatically
- **Environment variable tokens** — tokens in `BEARER_TOKEN_<SERVERNAME>` / `BEARER_TOKEN` are used first, for local development and testing

## Service Registration

```csharp
using Microsoft.Agents.A365.Tooling.Extensions.AgentFramework.Extensions;

// Program.cs
builder.Services.AddHttpClient();
builder.Services.AddMcpServices();
```

`AddHttpClient()` supplies the required `IHttpClientFactory`. `AddMcpServices()` registers the two scoped services:
- `IMcpToolServerConfigurationService` → `McpToolServerConfigurationService` (scoped)
- `IMcpToolRegistrationService` → `McpToolRegistrationService` (scoped)

## Usage

### MCP tools for one turn

Each MCP tool calls its server through an MCP client that sends the request headers, including the `Authorization` token, of the call that created it. Get the MCP tools for each turn with `GetMcpToolSetAsync`, build the turn's agent from them, and dispose the tool set when the turn ends with `await using`. Disposing it ends the MCP sessions and closes the connections; tools from a disposed tool set can't be invoked.

```csharp
using Microsoft.Agents.A365.Tooling.Extensions.AgentFramework.Services;
using Microsoft.Agents.Builder;
using Microsoft.Agents.Builder.App;
using Microsoft.Agents.Builder.State;
using Microsoft.Agents.Core.Models;
using Microsoft.Extensions.AI;

public class MyAgent : AgentApplication
{
    private readonly IMcpToolRegistrationService _mcpTools;
    private readonly IChatClient _chatClient;

    public MyAgent(AgentApplicationOptions options, IMcpToolRegistrationService mcpTools, IChatClient chatClient)
        : base(options)
    {
        _mcpTools = mcpTools;
        _chatClient = chatClient;
        OnActivity(ActivityTypes.Message, OnMessageAsync);
    }

    private async Task OnMessageAsync(ITurnContext turnContext, ITurnState turnState, CancellationToken cancellationToken)
    {
        // The MCP clients are disposed when the turn ends, which ends their MCP sessions and closes their connections.
        await using var mcpTools = await _mcpTools.GetMcpToolSetAsync(
            agentUserId: turnContext.Activity.Recipient.AgenticAppId,
            userAuthorization: UserAuthorization,
            authHandlerName: "agentic",
            turnContext: turnContext,
            cancellationToken: cancellationToken);

        var agent = _chatClient.AsAIAgent(
            instructions: "You are a helpful assistant.",
            tools: [.. mcpTools]);

        var response = await agent.RunAsync(turnContext.Activity.Text, cancellationToken: cancellationToken);
        await turnContext.SendActivityAsync(response.Text, cancellationToken: cancellationToken);
    }
}
```

Use the name of the auth handler that your agent configures for agentic requests. Don't cache MCP tools across turns or identities.

### Tools without a lifetime

Neither `AddToolServersToAgent` nor `GetMcpToolsAsync` disposes the MCP clients it creates. Prefer `GetMcpToolSetAsync` for one turn. When using the Tooling Gateway, `AddToolServersToAgent` needs an explicit discovery token, even if you pass `UserAuthorization` and an auth handler. Acquire it using your application's `IConfiguration`:

```csharp
using Microsoft.Agents.A365.Runtime.Authentication;
using Microsoft.Agents.AI;

var gatewayToken = await AgenticAuthenticationService.GetAgenticUserTokenAsync(
    UserAuthorization, "agentic", turnContext, configuration);

AIAgent agent = await _mcpTools.AddToolServersToAgent(
    chatClient: _chatClient,
    agentInstructions: "You are a helpful assistant.",
    initialTools: [],
    agentUserId: turnContext.Activity.Recipient.AgenticAppId,
    userAuthorization: UserAuthorization,
    authHandlerName: "agentic",
    turnContext: turnContext,
    authToken: gatewayToken);

// GetMcpToolsAsync can acquire the discovery token using these authorization arguments.
IList<AITool> tools = await _mcpTools.GetMcpToolsAsync(
    agentUserId: turnContext.Activity.Recipient.AgenticAppId,
    userAuthorization: UserAuthorization,
    authHandlerName: "agentic",
    turnContext: turnContext);
```

### Sending chat history

```csharp
// From a list of ChatMessage objects
OperationResult result = await _mcpTools.SendChatHistoryAsync(chatMessages, turnContext, cancellationToken);
```

## Authentication

The gateway discovery token is separate from the tokens used to connect to MCP servers. `GetMcpToolsAsync` and `GetMcpToolSetAsync` can acquire the discovery token when `authToken` is null and both authorization arguments are supplied. `AddToolServersToAgent` does not. In `Development`, discovery reads the local manifest instead of contacting the gateway.

After discovery, MCP servers authenticate with tokens from these sources, in order:

1. The `BEARER_TOKEN_<SERVERNAME>` or `BEARER_TOKEN` environment variables (or other configuration keys with those names), in any environment.
2. When `UserAuthorization` and `authHandlerName` are supplied, the agentic OBO flow through `AgenticMcpTokenProvider`:
   - **V1 servers** (no `audience` field, or `audience` matches the ATG App ID) — receive the shared ATG-scoped token.
   - **V2 servers** (`audience` identifies a different application) — receive a token scoped to `{audience}/{scope}` or `{audience}/.default`.

MCP servers without a token are skipped and logged. If you don't pass `UserAuthorization` and `authHandlerName`, set the environment variables, or the call returns no MCP tools.

For `BEARER_TOKEN_<SERVERNAME>`, the server name is uppercased and hyphens are replaced with underscores. For example, for a server named `my-mcp-server`, set `BEARER_TOKEN_MY_MCP_SERVER`.

## Environment Variables

| Variable | Purpose | Default |
|---|---|---|
| `ASPNETCORE_ENVIRONMENT` or `DOTNET_ENVIRONMENT` | Set to `Development` to read MCP servers from `ToolingManifest.json` instead of the Tooling Gateway, and to skip TLS certificate validation for MCP servers (development only) | — |
| `MCP_PLATFORM_ENDPOINT` | Override the Tooling Gateway base URL | `https://agent365.svc.cloud.microsoft` |
| `BEARER_TOKEN_<SERVERNAME>` | Per-server Bearer token | — |
| `BEARER_TOKEN` | Shared Bearer token fallback | — |

## Documentation

- [Microsoft Agent 365 tooling documentation](https://learn.microsoft.com/microsoft-agent-365/developer/tooling?tabs=dotnet)
- [Release notes](https://github.com/microsoft/Agent365-dotnet/blob/main/src/Tooling/Extensions/AgentFramework/CHANGELOG.md)

## Support

For how to file issues and get help, see [SUPPORT.md](https://github.com/microsoft/Agent365-dotnet/blob/main/SUPPORT.md). To report a security vulnerability, follow [SECURITY.md](https://github.com/microsoft/Agent365-dotnet/blob/main/SECURITY.md).

## Trademarks

*Microsoft, Windows, Microsoft Azure and/or other Microsoft products and services referenced in the documentation may be either trademarks or registered trademarks of Microsoft in the United States and/or other countries. The licenses for this project do not grant you rights to use any Microsoft names, logos, or trademarks. Microsoft's general trademark guidelines can be found at http://go.microsoft.com/fwlink/?LinkID=254653.*

## License

Copyright (c) Microsoft Corporation. All rights reserved.

Licensed under the MIT License.
