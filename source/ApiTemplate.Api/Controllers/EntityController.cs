using ApiTemplate.Borders.Models;
using ApiTemplate.Borders.UseCases.Entitities;
using Microsoft.AspNetCore.Mvc;

namespace ApiTemplate.Api.Controllers;

public abstract class EntityController<TModel>(
    ICreateEntityUseCase<TModel>  createActorUseCase,
    IReadEntityUseCase<TModel>    readActorUseCase,
    IReadAllEntityUseCase<TModel> readAllActorUseCase,
    IUpdateEntityUseCase<TModel>  updateActorUseCase,
    IDeleteEntityUseCase          deleteActorUseCase
) : BaseController
where TModel : IEntityModel
{
    [HttpPost]
    public virtual async Task<ActionResult<int>> Post([FromBody] TModel model) =>
        this.Resolve(await createActorUseCase.Execute(model));

    [HttpGet("{id}")]
    public virtual async Task<ActionResult<TModel?>> Get(int id)
    {
        var result = await readActorUseCase.Execute(id);

        return result.IsSuccess ? this.Ok(result.Value) : this.NotFound();
    }

    [HttpGet]
    public virtual async Task<ActionResult<TModel[]>> GetAll() =>
        this.Resolve(await readAllActorUseCase.Execute());

    [HttpPut]
    public virtual async Task<ActionResult> Put([FromBody] TModel model) =>
        this.Resolve(await updateActorUseCase.Execute(model));

    [HttpDelete("{id}")]
    public virtual async Task<ActionResult> Delete(int id)
    {
        await deleteActorUseCase.Execute(id);

        return this.Ok();
    }
}
