using FluentValidation; using Microsoft.AspNetCore.Mvc; using TiendaOnlineAPI.DTOs; using TiendaOnlineAPI.Services;
namespace TiendaOnlineAPI.Controllers;
[ApiController,Route("api/auth")]
public class AuthController(AuthService auth):ControllerBase{
 [HttpPost("register")] public async Task<ActionResult<LoginResponseDto>> Register(RegisterDto dto){if(string.IsNullOrWhiteSpace(dto.Nombre)||string.IsNullOrWhiteSpace(dto.Email)||dto.Password.Length<8)return BadRequest(new ApiMessage("Nombre, correo y contraseña de al menos 8 caracteres son obligatorios."));var r=await auth.RegisterAsync(dto);return r.Error!=null?BadRequest(new ApiMessage(r.Error)):Ok(r.Data);}
 [HttpPost("login")] public async Task<ActionResult<LoginResponseDto>> Login(LoginDto dto){if(string.IsNullOrWhiteSpace(dto.Email)||string.IsNullOrWhiteSpace(dto.Password))return BadRequest(new ApiMessage("Correo y contraseña son obligatorios."));var r=await auth.LoginAsync(dto);return r.Error!=null?Unauthorized(new ApiMessage(r.Error)):Ok(r.Data);}
}
