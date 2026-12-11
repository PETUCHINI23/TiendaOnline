using FluentValidation; using Microsoft.AspNetCore.Mvc; using TiendaOnlineAPI.DTOs; using TiendaOnlineAPI.Services;
namespace TiendaOnlineAPI.Controllers;
[Route("api/pagos")]
public class PagosController(ICrudService<PagoReadDto,PagoCreateDto,PagoUpdateDto> service,IValidator<PagoCreateDto> cv,IValidator<PagoUpdateDto> uv):CrudController<PagoReadDto,PagoCreateDto,PagoUpdateDto>(service,cv,uv) { }
