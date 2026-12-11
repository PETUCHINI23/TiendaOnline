using FluentValidation; using Microsoft.AspNetCore.Mvc; using TiendaOnlineAPI.DTOs; using TiendaOnlineAPI.Services;
namespace TiendaOnlineAPI.Controllers;
[ApiController]
public abstract class CrudController<TRead,TCreate,TUpdate>(ICrudService<TRead,TCreate,TUpdate> service,IValidator<TCreate> createValidator,IValidator<TUpdate> updateValidator):ControllerBase where TRead:class,IHasId where TCreate:class where TUpdate:class {
 [HttpGet] public virtual async Task<ActionResult<List<TRead>>> GetAll()=>Ok(await service.GetAllAsync());
 [HttpGet("{id:int}")] public virtual async Task<ActionResult<TRead>> GetById(int id){var r=await service.GetByIdAsync(id);return r.NotFound?NotFound(new ApiMessage("Registro no encontrado.")):Ok(r.Data);}
 [HttpPost] public virtual async Task<ActionResult<TRead>> Create(TCreate dto){var v=await createValidator.ValidateAsync(dto);if(!v.IsValid)return BadRequest(new { errores=v.Errors.Select(x=>x.ErrorMessage)});var r=await service.CreateAsync(dto);if(r.Error!=null)return BadRequest(new ApiMessage(r.Error));return CreatedAtAction(nameof(GetById),new{id=r.Data!.Id},r.Data);}
 [HttpPut("{id:int}")] public virtual async Task<ActionResult<TRead>> Update(int id,TUpdate dto){var v=await updateValidator.ValidateAsync(dto);if(!v.IsValid)return BadRequest(new { errores=v.Errors.Select(x=>x.ErrorMessage)});var r=await service.UpdateAsync(id,dto);if(r.NotFound)return NotFound(new ApiMessage("Registro no encontrado."));if(r.Error!=null)return BadRequest(new ApiMessage(r.Error));return Ok(r.Data);}
 [HttpDelete("{id:int}")] public virtual async Task<IActionResult> Delete(int id)=>await service.DeleteAsync(id)?NoContent():NotFound(new ApiMessage("Registro no encontrado."));
}
