using System.Diagnostics.CodeAnalysis;

namespace ApiTemplate.Borders.Shared;

public readonly struct Result(Exception exception)
{
    public Exception? Exception { get; } = exception;

    [MemberNotNullWhen(false, nameof(Exception))]
    public readonly bool IsSuccess => this.Exception == null;

    [MemberNotNullWhen(true, nameof(Exception))]
    public readonly bool IsFailure => this.Exception != null;

    public static Result Success() => default;
    public static Result Failure(Exception exception) => new(exception);

    public static implicit operator Result(bool result) => result ? Success() : Failure(new InvalidOperationException());
    public static implicit operator Result(Exception exception) => new(exception);
}

public readonly struct Result<T>
{
    public Exception? Exception { get; }
    public T?         Value     { get; }

    [MemberNotNullWhen(true, nameof(Value))]
    [MemberNotNullWhen(false, nameof(Exception))]
    public readonly bool IsSuccess => this.Exception == null;

    [MemberNotNullWhen(true, nameof(Exception))]
    [MemberNotNullWhen(false, nameof(Value))]
    public readonly bool IsFailure => this.Exception != null;

    public Result(T value) =>
        this.Value = value;

    public Result(Exception exception) =>
        this.Exception = exception;

    public static Result<T> Success(T value) => new(value);
    public static Result<T> Failure(Exception exception) => new(exception);

    public static implicit operator T(in Result<T> result)         => result.IsSuccess ? result.Value : throw result.Exception;
    public static implicit operator Result<T>(T value)             => new(value);
    public static implicit operator Result<T>(Exception exception) => new(exception);
}
