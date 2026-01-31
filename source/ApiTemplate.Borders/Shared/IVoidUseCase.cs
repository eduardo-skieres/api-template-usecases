namespace ApiTemplate.Borders.Shared;

public interface IVoidUseCase
{
    public Task<Result> Execute();
}

public interface IVoidUseCase<TRequest>
{
    public Task<Result> Execute(TRequest request);
}
