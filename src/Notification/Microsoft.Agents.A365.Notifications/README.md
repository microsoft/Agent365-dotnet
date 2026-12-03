# Microsoft.Agents.A365.Notifications

Handles Microsoft Agent 365 notifications in agents built with the Microsoft 365 Agents SDK. Register handlers on an `AgentApplication` for email, Word, Excel, and PowerPoint notifications, and for agentic user lifecycle events, and read the notification contents through typed models.

## Requirements

- .NET 10. Starting with 3.0.0, this package targets `net10.0` only, so applications must target `net10.0` or later and run on the .NET 10 runtime.
- An agent built on `AgentApplication` from the [Microsoft 365 Agents SDK](https://learn.microsoft.com/microsoft-365/agents-sdk/).

## Installation

Replace `VERSION` with a published v3 version, including the suffix for a preview.

```bash
dotnet add package Microsoft.Agents.A365.Notifications --version VERSION
```

## Usage

Register a handler in your agent's constructor. Each handler receives the turn context, the turn state, and an `AgentNotificationActivity` with the notification's typed contents.

```csharp
using AgentNotification;
using Microsoft.Agents.A365.Notifications.Models;
using Microsoft.Agents.Builder;
using Microsoft.Agents.Builder.App;
using Microsoft.Agents.Builder.State;

public class MyAgent : AgentApplication
{
    public MyAgent(AgentApplicationOptions options) : base(options)
    {
        this.OnAgenticEmailNotification(OnEmailNotificationAsync);
        this.OnAgenticUserIdentityCreatedNotification(OnUserIdentityCreatedAsync);
    }

    private async Task OnEmailNotificationAsync(
        ITurnContext turnContext,
        ITurnState turnState,
        AgentNotificationActivity notification,
        CancellationToken cancellationToken)
    {
        EmailReference? email = notification.EmailNotification;

        // Reply to the email with an HTML body.
        var reply = turnContext.Activity.CreateEmailResponseActivity("<p>Thanks, I'm on it.</p>");
        await turnContext.SendActivityAsync(reply, cancellationToken);
    }

    private Task OnUserIdentityCreatedAsync(
        ITurnContext turnContext,
        ITurnState turnState,
        AgentNotificationActivity notification,
        CancellationToken cancellationToken) => Task.CompletedTask;
}
```

### Handlers

| Method | Notifications |
|---|---|
| `OnAgenticEmailNotification` | Email (`agents:email`), with the email in `EmailNotification` |
| `OnAgenticWordNotification`, `OnAgenticExcelNotification`, `OnAgenticPowerPointNotification` | Word, Excel, and PowerPoint comment notifications (`WpxCommentNotification`) |
| `OnLifecycleNotification` | All agentic user lifecycle events |
| `OnAgenticUserIdentityCreatedNotification`, `OnAgenticUserWorkloadOnboardingNotification`, `OnAgenticUserDeletedNotification`, `OnAgenticUserUndeletedNotification`, `OnAgenticUserIdentityUpdatedNotification`, `OnAgenticUserManagerUpdatedNotification`, `OnAgenticUserEnabledNotification`, `OnAgenticUserDisabledNotification` | Individual agentic user lifecycle events |
| `OnAgentNotification` | Notifications from a specific channel |

Every method accepts an optional route `rank` and `autoSignInHandlers`, so a handler can run after automatic sign-in.

## Documentation

- [Microsoft Agent 365 developer documentation](https://learn.microsoft.com/microsoft-agent-365/developer/)
- [Release notes](https://github.com/microsoft/Agent365-dotnet/blob/main/CHANGELOG.md)

## Support

For how to file issues and get help, see [SUPPORT.md](https://github.com/microsoft/Agent365-dotnet/blob/main/SUPPORT.md). To report a security vulnerability, follow [SECURITY.md](https://github.com/microsoft/Agent365-dotnet/blob/main/SECURITY.md).

## License

Copyright (c) Microsoft Corporation. All rights reserved.

Licensed under the MIT License.
