# Microsoft.Agents.A365.Tooling.Extensions.SemanticKernel

Semantic Kernel integration extensions for the Microsoft Agent 365 Tooling SDK. This package discovers the Agent 365 MCP (Model Context Protocol) servers configured for an agent and adds their tools to a Semantic Kernel `Kernel` as plugins, one plugin per MCP server.

## Requirements

- .NET 10. Starting with 3.0.0, this package targets `net10.0` only, so applications must target `net10.0` or later and run on the .NET 10 runtime.

## Installation

Replace `VERSION` with the v3 version you want. The `3.0.0-preview.1` package predates the `RemoveToolServersAsync` example below.

```bash
dotnet add package Microsoft.Agents.A365.Tooling.Extensions.SemanticKernel --version VERSION
```

## Service Registration

```csharp
using Microsoft.Agents.A365.Tooling.Extensions.SemanticKernel.Extensions;

// Program.cs
builder.Services.AddMcpServices();
```

The Semantic Kernel extension's `AddMcpServices()` calls `AddHttpClient()` to provide `IHttpClientFactory` and registers these scoped services:
- `IMcpToolServerConfigurationService` → `McpToolServerConfigurationService` (scoped)
- `IMcpToolRegistrationService` → `McpToolRegistrationService` (scoped)

## Usage

### MCP tools for one turn

Each MCP plugin calls its server through an MCP client that sends the request headers, including the `Authorization` token, of the call that registered it. Register the MCP tools for each turn on a kernel used for that turn only, such as a `Kernel.Clone()` copy of a base kernel, and call `RemoveToolServersAsync` on that kernel when the turn ends:

```csharp
using Microsoft.Agents.A365.Tooling.Extensions.SemanticKernel.Services;
using Microsoft.Agents.Builder;
using Microsoft.Agents.Builder.App;
using Microsoft.Agents.Builder.State;
using Microsoft.Agents.Core.Models;
using Microsoft.SemanticKernel;

public class MyAgent : AgentApplication
{
    private readonly IMcpToolRegistrationService _mcpTools;
    private readonly Kernel _baseKernel;

    public MyAgent(AgentApplicationOptions options, IMcpToolRegistrationService mcpTools, Kernel baseKernel)
        : base(options)
    {
        _mcpTools = mcpTools;
        _baseKernel = baseKernel;
        OnActivity(ActivityTypes.Message, OnMessageAsync);
    }

    private async Task OnMessageAsync(ITurnContext turnContext, ITurnState turnState, CancellationToken cancellationToken)
    {
        // A copy of the base kernel for this turn only.
        Kernel kernel = _baseKernel.Clone();
        try
        {
            await _mcpTools.AddToolServersToAgentAsync(kernel, UserAuthorization, "agentic", turnContext);

            // Run the turn with this kernel, for example with a ChatCompletionAgent.
        }
        finally
        {
            // Removes the MCP plugins and disposes their MCP clients, which ends their MCP sessions and closes their connections.
            await _mcpTools.RemoveToolServersAsync(kernel);
        }
    }
}
```

- Use the name of the auth handler that your agent configures for agentic requests.
- Turns that run concurrently must each use their own kernel. Overlapping `AddToolServersToAgentAsync` or `RemoveToolServersAsync` calls for one kernel throw `InvalidOperationException`.
- Calling `AddToolServersToAgentAsync` again with the same kernel replaces its MCP plugins and disposes the MCP clients of the earlier call. Plugins that you added yourself are kept.
- MCP plugins carried over by `Kernel.Clone()` are removed from the copy, but their MCP clients are disposed only by the kernel that added them.
- Use MCP functions only through the plugins that the service adds. Copies of them in other plugins or kernels fail once their MCP client is disposed.
- MCP tools whose name, combined with the MCP server name and a separator, is longer than 64 characters are left out.

### Sending chat history

```csharp
OperationResult result = await _mcpTools.SendChatHistoryAsync(turnContext, chatHistory, cancellationToken);
```

`ChatHistory` messages don't have timestamps, so each message is sent with the current UTC time.

## Authentication

MCP servers authenticate with tokens from these sources, in order:

1. The `BEARER_TOKEN_<SERVERNAME>` or `BEARER_TOKEN` environment variables (or other configuration keys with those names), in any environment.
2. When `UserAuthorization` and `authHandlerName` are supplied, the agentic OBO flow. V1 servers receive the shared ATG-scoped token; V2 servers (with their own `audience`) receive an audience-scoped token.

MCP servers without a token are skipped and logged.

## Environment Variables

| Variable | Purpose | Default |
|---|---|---|
| `ASPNETCORE_ENVIRONMENT` or `DOTNET_ENVIRONMENT` | Set to `Development` to read MCP servers from `ToolingManifest.json` instead of the Tooling Gateway, and to skip TLS certificate validation for MCP servers (development only) | — |
| `MCP_PLATFORM_ENDPOINT` | Override the Tooling Gateway base URL | `https://agent365.svc.cloud.microsoft` |
| `BEARER_TOKEN_<SERVERNAME>` | Per-server Bearer token | — |
| `BEARER_TOKEN` | Shared Bearer token fallback | — |

## Documentation

- [Microsoft Agent 365 tooling documentation](https://learn.microsoft.com/microsoft-agent-365/developer/tooling?tabs=dotnet)
- [Release notes](https://github.com/microsoft/Agent365-dotnet/blob/main/src/Tooling/Extensions/SemanticKernel/CHANGELOG.md)

## Support

For how to file issues and get help, see [SUPPORT.md](https://github.com/microsoft/Agent365-dotnet/blob/main/SUPPORT.md). To report a security vulnerability, follow [SECURITY.md](https://github.com/microsoft/Agent365-dotnet/blob/main/SECURITY.md).

## Trademarks

*Microsoft, Windows, Microsoft Azure and/or other Microsoft products and services referenced in the documentation may be either trademarks or registered trademarks of Microsoft in the United States and/or other countries. The licenses for this project do not grant you rights to use any Microsoft names, logos, or trademarks. Microsoft's general trademark guidelines can be found at http://go.microsoft.com/fwlink/?LinkID=254653.*

## License

Copyright (c) Microsoft Corporation. All rights reserved.

Licensed under the MIT License.
