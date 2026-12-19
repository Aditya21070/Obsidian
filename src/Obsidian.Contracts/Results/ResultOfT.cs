namespace Obsidian.Contracts.Results;

/// <summary>
/// Represents the outcome of an operation that returns a value.
/// </summary>
/// <typeparam name="TValue">The value type.</typeparam>
public readonly record struct Result<TValue>
{
    #region Constructors

    private Result(bool isSuccess, TValue? value, Error? error)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets a value indicating whether the operation succeeded.
    /// </summary>
    public bool IsSuccess { get; }

    /// <summary>
    /// Gets a value indicating whether the operation failed.
    /// </summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>
    /// Gets the success value.
    /// </summary>
    public TValue? Value { get; }

    /// <summary>
    /// Gets the error when the operation failed.
    /// </summary>
    public Error? Error { get; }

    #endregion

    #region Public API

    /// <summary>
    /// Creates a successful result.
    /// </summary>
    /// <param name="value">The success value.</param>
    /// <returns>A successful result.</returns>
    public static Result<TValue> Success(TValue value) => new(true, value, null);

    /// <summary>
    /// Creates a failed result.
    /// </summary>
    /// <param name="error">The error describing the failure.</param>
    /// <returns>A failed result.</returns>
    public static Result<TValue> Failure(Error error) => new(false, default, error);

    /// <summary>
    /// Maps a successful value to another value.
    /// </summary>
    /// <typeparam name="TOut">The output type.</typeparam>
    /// <param name="map">The mapping function.</param>
    /// <returns>A mapped result.</returns>
    public Result<TOut> Map<TOut>(Func<TValue, TOut> map) =>
        IsSuccess ? Result<TOut>.Success(map(Value!)) : Result<TOut>.Failure(Error!);

    /// <summary>
    /// Binds a successful value to another result-producing function.
    /// </summary>
    /// <typeparam name="TOut">The output type.</typeparam>
    /// <param name="bind">The binding function.</param>
    /// <returns>The bound result.</returns>
    public Result<TOut> Bind<TOut>(Func<TValue, Result<TOut>> bind) =>
        IsSuccess ? bind(Value!) : Result<TOut>.Failure(Error!);

    /// <summary>
    /// Executes one of the provided functions based on the result state.
    /// </summary>
    /// <typeparam name="TOut">The output type.</typeparam>
    /// <param name="onSuccess">Function executed on success.</param>
    /// <param name="onFailure">Function executed on failure.</param>
    /// <returns>The mapped output.</returns>
    public TOut Match<TOut>(Func<TValue, TOut> onSuccess, Func<Error, TOut> onFailure) =>
        IsSuccess ? onSuccess(Value!) : onFailure(Error!);

    /// <summary>
    /// Executes a side effect when the result is successful.
    /// </summary>
    /// <param name="action">The action to execute.</param>
    /// <returns>The original result.</returns>
    public Result<TValue> Tap(Action<TValue> action)
    {
        if (IsSuccess)
        {
            action(Value!);
        }

        return this;
    }

    #endregion
}
