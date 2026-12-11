using System.Security.Claims; using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc;
namespace TiendaOnlineAPI.Controllers;
[ApiController,Route("api/perfil"),Authorize]
public class PerfilController:ControllerBase{
 [HttpGet("me")] public IActionResult Me()=>Ok(new{id=User.FindFirstValue(ClaimTypes.NameIdentifier),nombre=User.Identity?.Name,email=User.FindFirstValue(ClaimTypes.Email)});
}
