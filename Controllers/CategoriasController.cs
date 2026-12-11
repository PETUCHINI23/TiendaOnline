using FluentValidation; using Microsoft.AspNetCore.Mvc; using TiendaOnlineAPI.DTOs; using TiendaOnlineAPI.Services;
namespace TiendaOnlineAPI.Controllers;
[Route("api/categorias")]
public class CategoriasController(ICrudService<CategoriaReadDto,CategoriaCreateDto,CategoriaUpdateDto> service,IValidator<CategoriaCreateDto> cv,IValidator<CategoriaUpdateDto> uv):CrudController<CategoriaReadDto,CategoriaCreateDto,CategoriaUpdateDto>(service,cv,uv) { }
