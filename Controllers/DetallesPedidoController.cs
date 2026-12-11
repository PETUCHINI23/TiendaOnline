using FluentValidation; using Microsoft.AspNetCore.Mvc; using TiendaOnlineAPI.DTOs; using TiendaOnlineAPI.Services;
namespace TiendaOnlineAPI.Controllers;
[Route("api/detallespedido")]
public class DetallesPedidoController(ICrudService<DetallePedidoReadDto,DetallePedidoCreateDto,DetallePedidoUpdateDto> service,IValidator<DetallePedidoCreateDto> cv,IValidator<DetallePedidoUpdateDto> uv):CrudController<DetallePedidoReadDto,DetallePedidoCreateDto,DetallePedidoUpdateDto>(service,cv,uv) { }
