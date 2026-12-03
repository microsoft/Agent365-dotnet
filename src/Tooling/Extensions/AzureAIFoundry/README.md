# Microsoft.Agents.A365.Tooling.Extensions.AzureAIFoundry

Azure AI Foundry integration extensions for the Microsoft Agent 365 Tooling SDK. This package discovers the Agent 365 MCP (Model Context Protocol) servers configured for an agent and adds them to an Azure AI Foundry persistent agent as MCP tool definitions and tool resources.

## Requirements

- .NET 10. Starting with 3.0.0, this package targets `net10.0` only, so applications must target `net10.0` or later and run on the .NET 10 runtime.
- An Azure AI Foundry project and a `PersistentAgentsClient` from the `Azure.AI.Agents.Persistent` package.

## Installation

Replace `VERSION` with the v3 version you want. The `3.0.0-preview.1` package predates the client disposal and empty-resource handling described below.

```bash
dotnet add package Microsoft.Agents.A365.Tooling.Extensions.AzureAIFoundry --version VERSION
```

## Service Registration

```csharp
using Microsoft.Agents.A365.Tooling.Extensions.AzureFoundry.Extensions;

// Program.cs
builder.Services.AddMcpServices();
```

`AddMcpServices()` registers:
- `IMcpToolServerConfigurationService` → `McpToolServerConfigurationService` (scoped)
- `IMcpToolRegistrationService` → `McpToolRegistrationService` (scoped)

The namespaces of this package are `Microsoft.Agents.A365.Tooling.Extensions.AzureFoundry.*`.

## Usage

### Update the agent with its MCP servers

`AddToolServersToAgentAsync` updates the persistent agent identified by the agentic app ID of the activity's recipient. It sets an MCP tool definition and an MCP tool resource for each MCP server found, including the `Authorization` header that Azure AI Foundry sends to the server:

```csharp
using Azure.AI.Agents.Persistent;
using Microsoft.Agents.A365.Tooling.Extensions.AzureFoundry.Services;
using Microsoft.Agents.Builder;
using Microsoft.Agents.Builder.App;
using Microsoft.Agents.Builder.State;
using Microsoft.Agents.Core.Models;

public class MyAgent : AgentApplication
{
    private readonly IMcpToolRegistrationService _mcpTools;
    private readonly PersistentAgentsClient _agentClient;

    public MyAgent(AgentApplicationOptions options, IMcpToolRegistrationService mcpTools, PersistentAgentsClient agentClient)
        : base(options)
    {
        _mcpTools = mcpTools;
        _agentClient = agentClient;
        OnActivity(ActivityTypes.Message, OnMessageAsync);
    }

    private async Task OnMessageAsync(ITurnContext turnContext, ITurnState turnState, CancellationToken cancellationToken)
    {
        await _mcpTools.AddToolServersToAgentAsync(_agentClient, UserAuthorization, "agentic", turnContext);

        // Create a thread and a run for the agent. Azure AI Foundry calls the MCP servers itself.
    }
}
```

Use the name of the auth handler that your agent configures for agentic requests.

### MCP tool lifetime

Azure AI Foundry calls the MCP servers itself, using the headers in the agent's MCP tool resources. The extension connects to the MCP servers only to find the ones that respond, so `AddToolServersToAgent`, `AddToolServersToAgentAsync`, and `GetMcpToolDefinitionsAndResourcesAsync` dispose the MCP clients they create once the tool definitions and resources are built. You don't need to dispose anything.

Each update replaces the agent's MCP tools and MCP tool resources. When no MCP servers are found, `AddToolServersToAgent` and `AddToolServersToAgentAsync` send an empty MCP resource list, which clears the MCP resources and headers set by an earlier update. The MCP tool resources carry the tokens acquired by the call that built them, so update the agent before the runs that use its MCP tools.

### Build the definitions yourself

`GetMcpToolDefinitionsAndResourcesAsync` returns the MCP tool definitions and tool resources without updating an agent, for example to create an agent. Its `ToolResources` is `null` when no MCP servers are found. When you update an existing agent with the result, send an empty MCP resource list instead of `null`, because a `null` value is left out of the update request and the agent keeps its earlier MCP resources:

```csharp
var (toolDefinitions, toolResources) = await _mcpTools.GetMcpToolDefinitionsAndResourcesAsync(agentId, authToken, turnContext);

if (toolResources is null)
{
    toolResources = new ToolResources();
    toolResources.Mcp.Clear(); // Sent as "mcp": [] instead of being left out.
}

await _agentClient.Administration.UpdateAgentAsync(agentId, tools: toolDefinitions, toolResources: toolResources);
```

This overload authenticates MCP servers only with tokens from the `BEARER_TOKEN_<SERVERNAME>` or `BEARER_TOKEN` environment variables. Use `AddToolServersToAgentAsync` to acquire tokens through the agentic flow.

## Authentication

`AddToolServersToAgentAsync` authenticates MCP servers with tokens from these sources, in order:

1. The `BEARER_TOKEN_<SERVERNAME>` or `BEARER_TOKEN` environment variables (or other configuration keys with those names), in any environment.
2. When `UserAuthorization` and `authHandlerName` are supplied, the agentic OBO flow. V1 servers receive the shared ATG-scoped token; V2 servers (with their own `audience`) receive an audience-scoped token.

MCP servers without a token are skipped and logged. The synchronous `AddToolServersToAgent` uses only the environment variables.

## Environment Variables

| Variable | Purpose | Default |
|---|---|---|
| `ASPNETCORE_ENVIRONMENT` or `DOTNET_ENVIRONMENT` | Set to `Development` to read MCP servers from `ToolingManifest.json` instead of the Tooling Gateway, and to skip TLS certificate validation for MCP servers (development only) | — |
| `MCP_PLATFORM_ENDPOINT` | Override the Tooling Gateway base URL | `https://agent365.svc.cloud.microsoft` |
| `BEARER_TOKEN_<SERVERNAME>` | Per-server Bearer token | — |
| `BEARER_TOKEN` | Shared Bearer token fallback | — |

## Documentation

- [Microsoft Agent 365 tooling documentation](https://learn.microsoft.com/microsoft-agent-365/developer/tooling?tabs=dotnet)
- [Release notes](https://github.com/microsoft/Agent365-dotnet/blob/main/src/Tooling/Extensions/AzureAIFoundry/CHANGELOG.md)

## Support

For how to file issues and get help, see [SUPPORT.md](https://github.com/microsoft/Agent365-dotnet/blob/main/SUPPORT.md). To report a security vulnerability, follow [SECURITY.md](https://github.com/microsoft/Agent365-dotnet/blob/main/SECURITY.md).

## Trademarks

*Microsoft, Windows, Microsoft Azure and/or other Microsoft products and services referenced in the documentation may be either trademarks or registered trademarks of Microsoft in the United States and/or other countries. The licenses for this project do not grant you rights to use any Microsoft names, logos, or trademarks. Microsoft's general trademark guidelines can be found at http://go.microsoft.com/fwlink/?LinkID=254653.*

## License

Copyright (c) Microsoft Corporation. All rights reserved.

Licensed under the MIT License.
