# Microsoft Agent 365 Runtime

[![NuGet](https://img.shields.io/nuget/v/Microsoft.Agents.A365.Runtime.svg)](https://www.nuget.org/packages/Microsoft.Agents.A365.Runtime/)
[![Downloads](https://img.shields.io/nuget/dt/Microsoft.Agents.A365.Runtime.svg)](https://www.nuget.org/packages/Microsoft.Agents.A365.Runtime/)

The Microsoft Agent 365 Runtime SDK provides runtime utilities and services for building multi-tenant agent applications, including ASP.NET Core integration helpers and authorization services. The Microsoft Agent 365 Tooling packages build on it.

## Overview

The Runtime SDK simplifies building production-ready agent applications by providing:

- Multi-tenant context extraction from HTTP requests (`TenantContextHelper`)
- Agentic user token acquisition for agentic operations (`AgenticAuthenticationService`)
- Consistent success and failure results (`OperationResult`, `OperationError`)
- Performance-optimized helper methods

## Requirements

- .NET 10. Starting with 3.0.0, this package targets `net10.0` only, so applications must target `net10.0` or later and run on the .NET 10 runtime.

## Installation

Replace `VERSION` with a published v3 version, including the suffix for a preview.

```bash
dotnet add package Microsoft.Agents.A365.Runtime --version VERSION
```

## Documentation

- [Microsoft Agent 365 developer documentation](https://learn.microsoft.com/microsoft-agent-365/developer/)
- [Release notes](https://github.com/microsoft/Agent365-dotnet/blob/main/CHANGELOG.md)

Observability isn't part of this package. The `Microsoft.Agents.A365.Observability.*` packages are retired; see the [Observability migration guide](https://github.com/microsoft/Agent365-dotnet/blob/main/docs/observability-migration.md).

## Support

For how to file issues and get help, see [SUPPORT.md](https://github.com/microsoft/Agent365-dotnet/blob/main/SUPPORT.md). To report a security vulnerability, follow [SECURITY.md](https://github.com/microsoft/Agent365-dotnet/blob/main/SECURITY.md).

## Trademarks

*Microsoft, Windows, Microsoft Azure and/or other Microsoft products and services referenced in the documentation may be either trademarks or registered trademarks of Microsoft in the United States and/or other countries. The licenses for this project do not grant you rights to use any Microsoft names, logos, or trademarks. Microsoft's general trademark guidelines can be found at http://go.microsoft.com/fwlink/?LinkID=254653.*

## License

This project is licensed under the MIT License.
