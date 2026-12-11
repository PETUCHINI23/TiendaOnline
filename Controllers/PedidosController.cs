using FluentValidation; using Microsoft.AspNetCore.Mvc; using TiendaOnlineAPI.DTOs; using TiendaOnlineAPI.Services;
namespace TiendaOnlineAPI.Controllers;
[Route("api/pedidos")]
public class PedidosController(ICrudService<PedidoReadDto,PedidoCreateDto,PedidoUpdateDto> service,IValidator<PedidoCreateDto> cv,IValidator<PedidoUpdateDto> uv):CrudController<PedidoReadDto,PedidoCreateDto,PedidoUpdateDto>(service,cv,uv) { }
