namespace Obsidian.Contracts.Messaging;

/// <summary>
/// Represents a query message that produces a result.
/// </summary>
/// <typeparam name="TResult">The result type.</typeparam>
public interface IQuery<TResult> : IMessage;
