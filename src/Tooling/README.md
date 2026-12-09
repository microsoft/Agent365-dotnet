
# Microsoft Agent 365 Tooling

[![NuGet](https://img.shields.io/nuget/v/Microsoft.Agents.A365.Tooling.svg?label=Core)](https://www.nuget.org/packages/Microsoft.Agents.A365.Tooling/)
[![NuGet](https://img.shields.io/nuget/v/Microsoft.Agents.A365.Tooling.Extensions.SemanticKernel.svg?label=Semantic%20Kernel)](https://www.nuget.org/packages/Microsoft.Agents.A365.Tooling.Extensions.SemanticKernel/)
[![NuGet](https://img.shields.io/nuget/v/Microsoft.Agents.A365.Tooling.Extensions.AgentFramework.svg?label=Agent%20Framework)](https://www.nuget.org/packages/Microsoft.Agents.A365.Tooling.Extensions.AgentFramework/)
[![NuGet](https://img.shields.io/nuget/v/Microsoft.Agents.A365.Tooling.Extensions.AzureAIFoundry.svg?label=Azure%20AI%20Foundry)](https://www.nuget.org/packages/Microsoft.Agents.A365.Tooling.Extensions.AzureAIFoundry/)
[![Downloads](https://img.shields.io/nuget/dt/Microsoft.Agents.A365.Tooling.svg)](https://www.nuget.org/packages/Microsoft.Agents.A365.Tooling/)

The Microsoft Agent 365 Tooling SDK provides developer tools and utilities for building sophisticated agent applications with Model Context Protocol (MCP) tool server integration. This module simplifies the discovery and registration of tool servers with AI agent frameworks.

## Overview

The Tooling module enables developers to:

- Discover and list available MCP tool servers
- Automatically register tool servers with agent frameworks
- Integrate tools seamlessly with multiple AI frameworks
- Support both agentic authentication and custom authorization
- Manage tool server lifecycles and dependencies

## Installation

All v3 Tooling packages target `net10.0` only. Replace `VERSION` with the v3 version you want. The `3.0.0-preview.1` packages predate the per-turn MCP lifetime changes described below.

```bash
# Core tooling package
dotnet add package Microsoft.Agents.A365.Tooling --version VERSION

# For Semantic Kernel integration
dotnet add package Microsoft.Agents.A365.Tooling.Extensions.SemanticKernel --version VERSION

# For Agent Framework integration
dotnet add package Microsoft.Agents.A365.Tooling.Extensions.AgentFramework --version VERSION

# For Azure AI Foundry integration
dotnet add package Microsoft.Agents.A365.Tooling.Extensions.AzureAIFoundry --version VERSION
```

## Package Structure

The Tooling module provides MCP tool server integration through multiple packages:

### Core Package

- **[Microsoft.Agents.A365.Tooling](Core/README.md)** - Core MCP tool server configuration service and models

### Framework Extensions

- **[Microsoft.Agents.A365.Tooling.Extensions.SemanticKernel](Extensions/SemanticKernel/README.md)** - Semantic Kernel integration with automatic plugin registration
- **[Microsoft.Agents.A365.Tooling.Extensions.AgentFramework](Extensions/AgentFramework/README.md)** - Agent Framework integration returning immutable AIAgent
- **[Microsoft.Agents.A365.Tooling.Extensions.AzureAIFoundry](Extensions/AzureAIFoundry/README.md)** - Azure AI Foundry Persistent Agents integration

## MCP tool lifetime

Each MCP tool calls its server through an MCP client that sends the request headers, including the `Authorization` token, of the call that created it. Get MCP tools for each turn, don't cache them across turns or identities, and release their MCP clients when the turn ends. Starting with 3.0.0, each extension supports this:

| Extension | Per-turn pattern |
|---|---|
| Agent Framework | `await using` the `McpToolSet` returned by `GetMcpToolSetAsync`, and build the turn's agent from it. |
| Semantic Kernel | Call `AddToolServersToAgentAsync` on a `Kernel.Clone()` copy for the turn, and call `RemoveToolServersAsync` on that copy when the turn ends. |
| Azure AI Foundry | Refresh the persistent agent's MCP resources **before the turn's runs**: Foundry uses the `Authorization` headers saved on the agent. For an MCP-only agent, call `AddToolServersToAgentAsync`; for a mixed tool list, [update the definitions and resources together](Extensions/AzureAIFoundry/README.md#build-the-definitions-yourself). The extension disposes its discovery clients. |

## Support

For how to file issues and get help, see [SUPPORT.md](../../SUPPORT.md).

## Contributing

This project welcomes contributions and suggestions. See the [Contributing Guide](../../README.md#contributing) for details.

## Trademarks

*Microsoft, Windows, Microsoft Azure and/or other Microsoft products and services referenced in the documentation may be either trademarks or registered trademarks of Microsoft in the United States and/or other countries. The licenses for this project do not grant you rights to use any Microsoft names, logos, or trademarks. Microsoft's general trademark guidelines can be found at http://go.microsoft.com/fwlink/?LinkID=254653.*

## License

Copyright (c) Microsoft Corporation. All rights reserved.

Licensed under the MIT License - see the [LICENSE](../../LICENSE.md) file for details.
