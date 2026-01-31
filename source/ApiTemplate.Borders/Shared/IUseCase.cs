namespace ApiTemplate.Borders.Shared;

public interface IUseCase<TResponse>
{
    public Task<Result<TResponse>> Execute();
}

public interface IUseCase<TRequest, TResponse>
{
    public Task<Result<TResponse>> Execute(TRequest request);
}
