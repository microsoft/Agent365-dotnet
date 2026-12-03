# Microsoft.Agents.A365.Tooling

Core tooling functionality for MCP (Model Context Protocol) tool server management in Microsoft Agent 365 applications. This package discovers the MCP servers configured for an agent through the Agent 365 tooling gateway, connects to them, and lists their tools. The framework extensions for Agent Framework, Semantic Kernel, and Azure AI Foundry build on it.

## Requirements

- .NET 10. Starting with 3.0.0, this package targets `net10.0` only, so applications must target `net10.0` or later and run on the .NET 10 runtime.

## Installation

Replace `VERSION` with the v3 version you want. The `3.0.0-preview.1` package predates the `McpToolSet` example below.

```bash
dotnet add package Microsoft.Agents.A365.Tooling --version VERSION
```

Most agents use this package through a framework extension:

- [Microsoft.Agents.A365.Tooling.Extensions.AgentFramework](https://www.nuget.org/packages/Microsoft.Agents.A365.Tooling.Extensions.AgentFramework)
- [Microsoft.Agents.A365.Tooling.Extensions.SemanticKernel](https://www.nuget.org/packages/Microsoft.Agents.A365.Tooling.Extensions.SemanticKernel)
- [Microsoft.Agents.A365.Tooling.Extensions.AzureAIFoundry](https://www.nuget.org/packages/Microsoft.Agents.A365.Tooling.Extensions.AzureAIFoundry)

## MCP tool lifetime

Each MCP tool calls its server through an MCP client that sends the request headers, including the `Authorization` token, of the call that created it. Use the tools for one turn, and release their clients when the turn ends.

`IMcpToolServerConfigurationService.GetMcpToolSetAsync` returns the MCP servers and tools found for an agent, together with the MCP clients that serve them, as an `McpToolSet`. Dispose the tool set when the turn ends. Disposing it ends the clients' MCP sessions and closes their connections:

```csharp
using Microsoft.Agents.A365.Tooling.Services;

await using McpToolSet toolSet = await configurationService.GetMcpToolSetAsync(
    agentInstanceId, authToken, tokenProvider, turnContext, toolOptions, cancellationToken);

// McpToolSet enumerates every server's tools, and ToolsByServer groups them by MCP server name.
foreach (var tool in toolSet)
{
    Console.WriteLine(tool.Name);
}
```

`EnumerateToolsFromServersAsync`, `EnumerateAllToolsAsync`, and `GetMcpClientToolsAsync` return tools without disposing their MCP clients. A class that derives from `McpToolServerConfigurationService` and overrides those methods should also override `GetMcpToolSetAsync`, because the framework extensions call `GetMcpToolSetAsync`.

## Documentation

- [Microsoft Agent 365 tooling documentation](https://learn.microsoft.com/microsoft-agent-365/developer/tooling?tabs=dotnet)
- [Release notes](https://github.com/microsoft/Agent365-dotnet/blob/main/CHANGELOG.md)

## Support

For how to file issues and get help, see [SUPPORT.md](https://github.com/microsoft/Agent365-dotnet/blob/main/SUPPORT.md). To report a security vulnerability, follow [SECURITY.md](https://github.com/microsoft/Agent365-dotnet/blob/main/SECURITY.md).

## Trademarks

*Microsoft, Windows, Microsoft Azure and/or other Microsoft products and services referenced in the documentation may be either trademarks or registered trademarks of Microsoft in the United States and/or other countries. The licenses for this project do not grant you rights to use any Microsoft names, logos, or trademarks. Microsoft's general trademark guidelines can be found at http://go.microsoft.com/fwlink/?LinkID=254653.*

## License

Copyright (c) Microsoft Corporation. All rights reserved.

Licensed under the MIT License.
