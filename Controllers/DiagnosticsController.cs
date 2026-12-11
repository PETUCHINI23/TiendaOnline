using Microsoft.AspNetCore.Mvc;
using TiendaOnlineAPI.Services;
namespace TiendaOnlineAPI.Controllers;
[ApiController,Route("api/diagnostico")]
public class DiagnosticsController(RequestTraceService trace,AppInfoService appInfo):ControllerBase{
 [HttpGet("ciclos-di")]
 public IActionResult GetLifetimes()=>Ok(new{transientId=trace.Id,singletonName=appInfo.Name,singletonStartedAt=appInfo.StartedAt});
}
