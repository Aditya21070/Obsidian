namespace Obsidian.Contracts.Messaging;

/// <summary>
/// Represents a command message that produces a result.
/// </summary>
/// <typeparam name="TResult">The result type.</typeparam>
public interface ICommand<TResult> : IMessage;
