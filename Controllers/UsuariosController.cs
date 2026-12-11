using FluentValidation; using Microsoft.AspNetCore.Mvc; using TiendaOnlineAPI.DTOs; using TiendaOnlineAPI.Services;
namespace TiendaOnlineAPI.Controllers;
[Route("api/usuarios")]
public class UsuariosController(ICrudService<UsuarioReadDto,UsuarioCreateDto,UsuarioUpdateDto> service,IValidator<UsuarioCreateDto> cv,IValidator<UsuarioUpdateDto> uv):CrudController<UsuarioReadDto,UsuarioCreateDto,UsuarioUpdateDto>(service,cv,uv) { }
