// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.
namespace Microsoft.Agents.A365.Tooling.Extensions.AzureFoundry.Services;

using Microsoft.Agents.Builder;
using Microsoft.Agents.Builder.App.UserAuth;
using Microsoft.Agents.A365.Runtime;
using Microsoft.Agents.A365.Tooling.Models;
using Azure.AI.Agents;
using Azure.AI.Agents.Persistent;
using Azure.Identity;
using System.Collections.Generic;
using System.Threading;

/// <summary>
/// Provides methods for registering the Agent 365 MCP servers configured for an agent with Azure AI Foundry persistent agents.
/// </summary>
public interface IMcpToolRegistrationService
{
    /// <summary>
    /// Updates the Azure AI Foundry persistent agent for the current turn with the MCP servers configured for it.
    /// This is the primary method that customers should use in orchestrators with full authentication context.
    /// </summary>
    /// <param name="agentClient">The PersistentAgentsClient instance.</param>
    /// <param name="userAuthorization">User authorization context.</param>
    /// <param name="authHandlerName">Authentication Handler Name for use with the UserAuthorization System</param>
    /// <param name="turnContext">Turn context for the conversation.</param>
    /// <param name="authToken">
    /// Optional token for MCP server discovery through the tooling gateway. When <see langword="null"/>, and
    /// <paramref name="userAuthorization"/> and <paramref name="authHandlerName"/> are supplied, it's acquired through the agentic flow.
    /// </param>
    /// <returns>A task that completes when the agent is updated.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="agentClient"/> is <see langword="null"/>.</exception>
    /// <exception cref="Azure.RequestFailedException">Azure AI Foundry rejected the agent update.</exception>
    /// <remarks>
    /// <para>
    /// The agent to update is identified by the agentic app ID of the activity's recipient
    /// (<c>turnContext.Activity.Recipient.AgenticAppId</c>).
    /// Replaces the entire tool list, including any non-MCP tools, with the discovered MCP definitions.
    /// When no MCP servers are found, all tools and the previous MCP resources, including their headers, are cleared.
    /// </para>
    /// <para>
    /// Azure AI Foundry calls the MCP servers itself, using the headers in the agent's MCP tool resources. The MCP clients
    /// used to list the servers' tools are disposed before this method returns.
    /// </para>
    /// </remarks>
    Task AddToolServersToAgentAsync(
        PersistentAgentsClient agentClient,
        UserAuthorization userAuthorization,
        string authHandlerName,
        ITurnContext turnContext,
        string? authToken = null);

    /// <summary>
    /// Gets the MCP tool definitions and tool resources for the MCP servers configured for an agent.
    /// </summary>
    /// <param name="agentInstanceId">Agent Instance Id for the agent.</param>
    /// <param name="authToken">Token for MCP server discovery through the tooling gateway.</param>
    /// <param name="turnContext">Turn context for the conversation.</param>
    /// <returns>
    /// A tuple with an MCP tool definition for each MCP server whose tools were listed, and tool resources with the
    /// headers, including the <c>Authorization</c> header, that Azure AI Foundry sends to each server.
    /// </returns>
    /// <remarks>
    /// <para>
    /// <c>ToolResources</c> is <see langword="null"/> when no MCP servers are found. When you update an existing agent with
    /// the result, pass tool resources with an empty <c>Mcp</c> list instead of <see langword="null"/>: a <see langword="null"/>
    /// value is left out of the update request, so the agent keeps the MCP resources and headers set by an earlier update.
    /// The MCP clients used to list the servers' tools are disposed before this method returns.
    /// </para>
    /// <para>
    /// MCP servers authenticate only with tokens from the <c>BEARER_TOKEN_&lt;SERVERNAME&gt;</c> or <c>BEARER_TOKEN</c>
    /// environment variables. Servers without one, or whose tools can't be listed, are skipped and logged. To acquire
    /// tokens through the agentic flow, use <see cref="AddToolServersToAgentAsync"/>.
    /// </para>
    /// </remarks>
    Task<(IList<MCPToolDefinition> ToolDefinitions, ToolResources? ToolResources)> GetMcpToolDefinitionsAndResourcesAsync(
        string agentInstanceId,
        string authToken,
        ITurnContext turnContext);

    /// <summary>
    /// Sends chat history to the MCP platform for real-time threat protection.
    /// Messages are provided directly by the caller as Azure AI Foundry messages.
    /// </summary>
    /// <param name="turnContext">The turn context containing conversation information.</param>
    /// <param name="messages">The Azure AI Foundry persistent thread messages to send.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous operation that returns an <see cref="OperationResult"/> indicating success or failure.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="turnContext"/> or <paramref name="messages"/> is null.</exception>
    /// <exception cref="OperationCanceledException">Thrown when the operation is canceled via the <paramref name="cancellationToken"/>.</exception>
    /// <remarks>
    /// This method converts PersistentThreadMessage objects to the ChatHistoryMessage format and sends them to the MCP platform.
    /// The CreatedAt timestamp from Azure AI Foundry is preserved for each message.
    /// </remarks>
    Task<OperationResult> SendChatHistoryAsync(
        ITurnContext turnContext,
        PersistentThreadMessage[] messages,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends chat history to the MCP platform for real-time threat protection.
    /// Messages are provided directly by the caller as Azure AI Foundry messages.
    /// </summary>
    /// <param name="turnContext">The turn context containing conversation information.</param>
    /// <param name="messages">The Azure AI Foundry persistent thread messages to send.</param>
    /// <param name="toolOptions">Tool options for sending chat history.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous operation that returns an <see cref="OperationResult"/> indicating success or failure.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="turnContext"/>, <paramref name="messages"/>, or <paramref name="toolOptions"/> is null.</exception>
    /// <exception cref="OperationCanceledException">Thrown when the operation is canceled via the <paramref name="cancellationToken"/>.</exception>
    /// <remarks>
    /// This method converts PersistentThreadMessage objects to the ChatHistoryMessage format and sends them to the MCP platform.
    /// The CreatedAt timestamp from Azure AI Foundry is preserved for each message.
    /// </remarks>
    Task<OperationResult> SendChatHistoryAsync(
        ITurnContext turnContext,
        PersistentThreadMessage[] messages,
        ToolOptions toolOptions,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends chat history to the MCP platform for real-time threat protection.
    /// Messages are retrieved from the Azure AI Foundry Persistent Agents client.
    /// </summary>
    /// <param name="agentClient">The PersistentAgentsClient instance to retrieve messages from.</param>
    /// <param name="threadId">The thread ID containing the messages to send.</param>
    /// <param name="turnContext">The turn context containing conversation information.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous operation that returns an <see cref="OperationResult"/> indicating success or failure.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="agentClient"/>, <paramref name="threadId"/>, or <paramref name="turnContext"/> is null.</exception>
    /// <exception cref="OperationCanceledException">Thrown when the operation is canceled via the <paramref name="cancellationToken"/>.</exception>
    /// <remarks>
    /// This method retrieves messages from the Azure AI Foundry Persistent Agents client using the specified thread ID,
    /// converts them to the ChatHistoryMessage format, and sends them to the MCP platform.
    /// The CreatedAt timestamp from Azure AI Foundry is preserved for each message.
    /// </remarks>
    Task<OperationResult> SendChatHistoryAsync(
        PersistentAgentsClient agentClient,
        string threadId,
        ITurnContext turnContext,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends chat history to the MCP platform for real-time threat protection.
    /// Messages are retrieved from the Azure AI Foundry Persistent Agents client.
    /// </summary>
    /// <param name="agentClient">The PersistentAgentsClient instance to retrieve messages from.</param>
    /// <param name="threadId">The thread ID containing the messages to send.</param>
    /// <param name="turnContext">The turn context containing conversation information.</param>
    /// <param name="toolOptions">Tool options for sending chat history.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous operation that returns an <see cref="OperationResult"/> indicating success or failure.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="agentClient"/>, <paramref name="threadId"/>, <paramref name="turnContext"/>, or <paramref name="toolOptions"/> is null.</exception>
    /// <exception cref="OperationCanceledException">Thrown when the operation is canceled via the <paramref name="cancellationToken"/>.</exception>
    /// <remarks>
    /// This method retrieves messages from the Azure AI Foundry Persistent Agents client using the specified thread ID,
    /// converts them to the ChatHistoryMessage format, and sends them to the MCP platform.
    /// The CreatedAt timestamp from Azure AI Foundry is preserved for each message.
    /// </remarks>
    Task<OperationResult> SendChatHistoryAsync(
        PersistentAgentsClient agentClient,
        string threadId,
        ITurnContext turnContext,
        ToolOptions toolOptions,
        CancellationToken cancellationToken = default);
}