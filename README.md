# Microsoft Agent 365 SDK - C# /.NET

[![NuGet](https://img.shields.io/nuget/v/Microsoft.Agents.A365.Runtime.svg?label=NuGet&logo=nuget)](https://www.nuget.org/packages?q=Microsoft.Agents.A365)
[![NuGet Downloads](https://img.shields.io/nuget/dt/Microsoft.Agents.A365.Runtime.svg?label=Downloads&logo=nuget)](https://www.nuget.org/packages?q=Microsoft.Agents.A365)
[![Build Status](https://img.shields.io/github/actions/workflow/status/microsoft/Agent365-dotnet/.github/workflows/ci.yml?branch=main&label=Build&logo=github)](https://github.com/microsoft/Agent365-dotnet/actions)
[![License](https://img.shields.io/github/license/microsoft/Agent365-dotnet?label=License)](LICENSE.md)
[![.NET Version](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![Contributors](https://img.shields.io/github/contributors/microsoft/Agent365-dotnet?label=Contributors&logo=github)](https://github.com/microsoft/Agent365-dotnet/graphs/contributors)

> #### Note:
> Use the information in this README to contribute to this open-source project. To learn about using this SDK in your projects, refer to the [Microsoft Agent 365 Developer documentation](https://learn.microsoft.com/en-us/microsoft-agent-365/developer/).

> **Observability has moved:** This repository no longer builds or releases `Microsoft.Agents.A365.Observability.*` packages. Use [Microsoft.OpenTelemetry on NuGet](https://www.nuget.org/packages/Microsoft.OpenTelemetry) from the [Microsoft OpenTelemetry .NET distro](https://github.com/microsoft/opentelemetry-distro-dotnet/tree/main). See the [Observability migration guide](docs/observability-migration.md) for package and code changes.

The Microsoft Agent 365 SDK extends the Microsoft 365 Agents SDK with enterprise-grade capabilities for building sophisticated agents. This SDK provides notifications, runtime utilities, and tooling that help developers create production-ready agents for platforms including M365, Teams, Copilot Studio, and Webchat.

The Microsoft Agent 365 SDK focuses on three core areas:

- **Notifications**: Agent notification services and models for handling user notifications
- **Runtime**: Core utilities and extensions for agent runtime operations
- **Tooling**: Developer tools and utilities for building sophisticated agent applications

## Survey

Please help improve the Microsoft Agent 365 SDK and CLI by taking our survey: [Agent365 SDK Integration Feedback Survey](https://forms.office.com/r/wj0edu361y)

## Current Project State

This project is currently in active development. Packages are published to NuGet as they become available.

This branch documents the v3 SDK. It requires .NET 10, retires the Observability packages, and changes how MCP tool clients are disposed. See [CHANGELOG.md](CHANGELOG.md) for breaking changes and migration steps. The per-turn Tooling examples require a build that includes [the MCP lifetime changes](https://github.com/microsoft/Agent365-dotnet/pull/281); the `3.0.0-preview.1` Tooling packages do not include them.

### Public NuGet feed

See [nuget.org](https://www.nuget.org/packages?q=Microsoft.Agents.A365) for published versions. To install a preview, specify its exact version; an unversioned install selects the latest stable package. This repository builds six v3 packages:

| Package | Purpose |
|---|---|
| [Microsoft.Agents.A365.Notifications](src/Notification/Microsoft.Agents.A365.Notifications/README.md) | Microsoft 365 notification handling (email, Word, Excel, PowerPoint, and lifecycle events) |
| [Microsoft.Agents.A365.Runtime](src/Runtime/Core/README.md) | Tenant context, authorization, and operation results |
| [Microsoft.Agents.A365.Tooling](src/Tooling/Core/README.md) | MCP server discovery and MCP tool lifetime |
| [Microsoft.Agents.A365.Tooling.Extensions.AgentFramework](src/Tooling/Extensions/AgentFramework/README.md) | MCP tools for Microsoft Agent Framework agents |
| [Microsoft.Agents.A365.Tooling.Extensions.SemanticKernel](src/Tooling/Extensions/SemanticKernel/README.md) | MCP tools as Semantic Kernel plugins |
| [Microsoft.Agents.A365.Tooling.Extensions.AzureAIFoundry](src/Tooling/Extensions/AzureAIFoundry/README.md) | MCP tools for Azure AI Foundry persistent agents |

All packages target `net10.0` only. Applications that use them must target `net10.0` or later and run on the .NET 10 runtime.

## Working with this codebase

### Prerequisites

- .NET 10 SDK (10.0.100 or later; the minimum is set in `src/global.json`). Tests run on the .NET 10 runtime, which the SDK includes.
- Visual Studio 2026 (recommended; required to target `net10.0` in Visual Studio) or Visual Studio Code
- Git

### Building the project

1. Clone the repository:

   ```bash
   git clone https://github.com/microsoft/Agent365-dotnet.git
   cd Agent365-dotnet
   ```

2. Build the solution:

   ```bash
   dotnet build src/Microsoft.Agents.A365.Sdk.sln
   ```

3. Run tests:

   ```bash
   dotnet test src/Microsoft.Agents.A365.Sdk.sln
   ```

For more detailed build instructions, see the [build documentation](build/BUILD.md).

## Project Structure

- **src/Notification**: Microsoft Agent 365 Notifications - Agent notification services and models
- **src/Runtime**: Microsoft Agent 365 Runtime - Core runtime utilities (tenant context, authorization, operation results)
- **src/Tooling**: Microsoft Agent 365 Tooling - Agent tooling and MCP integration
  - Core: MCP server discovery and configuration
  - Extensions: MCP tool registration for Agent Framework, Semantic Kernel, and Azure AI Foundry
- **src/Tests**: Unit and integration tests
- **docs**: Design documentation and the [Observability migration guide](docs/observability-migration.md)

## Support

For how to get help and the level of support for this project, see [SUPPORT.md](SUPPORT.md). In summary:

- **Issues**: Please file issues in the [GitHub Issues](https://github.com/microsoft/Agent365-dotnet/issues) section
- **Documentation**: See the [Microsoft Agent 365 Developer documentation](https://learn.microsoft.com/en-us/microsoft-agent-365/developer/)
- **Security**: For security issues, please see [SECURITY.md](SECURITY.md)

## Contributing

This project welcomes contributions and suggestions. Most contributions require you to agree to a Contributor License Agreement (CLA) declaring that you have the right to, and actually do, grant us the rights to use your contribution. For details, visit <https://cla.opensource.microsoft.com>.

When you submit a pull request, a CLA bot will automatically determine whether you need to provide a CLA and decorate the PR appropriately (e.g., status check, comment). Simply follow the instructions provided by the bot. You will only need to do this once across all repos using our CLA.

This project has adopted the [Microsoft Open Source Code of Conduct](https://opensource.microsoft.com/codeofconduct/). For more information see the [Code of Conduct FAQ](https://opensource.microsoft.com/codeofconduct/faq/) or contact [opencode@microsoft.com](mailto:opencode@microsoft.com) with any additional questions or comments.

## Useful Links

### Microsoft 365 Agents SDK

The core SDK for building conversational AI agents for Microsoft 365 platforms.

- [Microsoft 365 Agents SDK - C# /.NET repository](https://github.com/Microsoft/Agents-for-net)
- [Microsoft 365 Agents SDK - NodeJS /TypeScript repository](https://github.com/Microsoft/Agents-for-js)
- [Microsoft 365 Agents SDK - Python repository](https://github.com/Microsoft/Agents-for-python)
- [Microsoft 365 Agents documentation](https://learn.microsoft.com/microsoft-365/agents-sdk/)

### Microsoft Agent 365 SDK

Enterprise-grade extensions for notifications, runtime utilities, and developer tools. Observability is maintained in the separate Microsoft OpenTelemetry distro linked above.

- [Microsoft Agent 365 SDK - C# /.NET repository](https://github.com/microsoft/Agent365-dotnet) - You are here
- [Microsoft Agent 365 SDK - Python repository](https://github.com/microsoft/Agent365-python)
- [Microsoft Agent 365 SDK - Node.js/TypeScript repository](https://github.com/microsoft/Agent365-nodejs)
- [Microsoft Agent 365 SDK Samples repository](https://github.com/microsoft/Agent365-Samples)
- [Microsoft Agent 365 developer documentation](https://learn.microsoft.com/en-us/microsoft-agent-365/developer/)

### Additional Resources

[.NET documentation](https://learn.microsoft.com/dotnet/api/?view=m365-agents-sdk&preserve-view=true)

## Trademarks

*Microsoft, Windows, Microsoft Azure and/or other Microsoft products and services referenced in the documentation may be either trademarks or registered trademarks of Microsoft in the United States and/or other countries. The licenses for this project do not grant you rights to use any Microsoft names, logos, or trademarks. Microsoft's general trademark guidelines can be found at http://go.microsoft.com/fwlink/?LinkID=254653.*

## License

Copyright (c) Microsoft Corporation. All rights reserved.

Licensed under the MIT License - see the [LICENSE](LICENSE.md) file for details.
