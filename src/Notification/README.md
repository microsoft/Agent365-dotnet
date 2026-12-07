# Microsoft Agent 365 Notifications SDK

[![NuGet](https://img.shields.io/nuget/v/Microsoft.Agents.A365.Notifications.svg)](https://www.nuget.org/packages/Microsoft.Agents.A365.Notifications/)
[![Downloads](https://img.shields.io/nuget/dt/Microsoft.Agents.A365.Notifications.svg)](https://www.nuget.org/packages/Microsoft.Agents.A365.Notifications/)

The Notification module provides a comprehensive framework for handling agent notification events in Microsoft 365 environments. It enables agents to respond to email notifications, document mentions, and other M365 notification types with type-safe, event-driven architectures.

## Overview

The Notification module offers:

- **Event-Driven Architecture**: Handle notifications asynchronously with pattern-based routing
- **Multiple Notification Types**: Support for email notifications, Word document @-mentions, and more
- **Type-Safe Models**: Strongly-typed notification models and enums for reliable development
- **Flexible Handler Registration**: Easy-to-use `OnAgentNotification` extension method with route ranking
- **Auto Sign-In Support**: Built-in authentication handler integration for secure notification processing

## Installation

Replace `VERSION` with a published v3 version, including the suffix for a preview.

```bash
dotnet add package Microsoft.Agents.A365.Notifications --version VERSION
```

Requires .NET 10. Starting with 3.0.0, the package targets `net10.0` only.

## Package Structure

- **[Microsoft.Agents.A365.Notifications](./Microsoft.Agents.A365.Notifications/README.md)** - Notification handling framework with event routing, type-safe models, and authentication support

## Support

For how to file issues and get help, see [SUPPORT.md](../../SUPPORT.md).

## Contributing

This project welcomes contributions and suggestions. See the [Contributing Guide](../../README.md#contributing) for details.

## Trademarks

*Microsoft, Windows, Microsoft Azure and/or other Microsoft products and services referenced in the documentation may be either trademarks or registered trademarks of Microsoft in the United States and/or other countries. The licenses for this project do not grant you rights to use any Microsoft names, logos, or trademarks. Microsoft's general trademark guidelines can be found at http://go.microsoft.com/fwlink/?LinkID=254653.*

## License

Copyright (c) Microsoft Corporation. All rights reserved.

Licensed under the MIT License - see the [LICENSE](../../LICENSE.md) file for details.