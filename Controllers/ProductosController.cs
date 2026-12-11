using FluentValidation; using Microsoft.AspNetCore.Mvc; using TiendaOnlineAPI.DTOs; using TiendaOnlineAPI.Services;
namespace TiendaOnlineAPI.Controllers;
[Route("api/productos")]
public class ProductosController(ICrudService<ProductoReadDto,ProductoCreateDto,ProductoUpdateDto> service,IValidator<ProductoCreateDto> cv,IValidator<ProductoUpdateDto> uv):CrudController<ProductoReadDto,ProductoCreateDto,ProductoUpdateDto>(service,cv,uv) { }
