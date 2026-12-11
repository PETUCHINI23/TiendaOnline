using Microsoft.AspNetCore.Mvc; using Microsoft.Extensions.DependencyInjection; using TiendaOnlineAPI.Services;
namespace TiendaOnlineAPI.Controllers;
[ApiController,Route("api/precios")]
public class PreciosController([FromKeyedServices("standard")] IPricingService pricing):ControllerBase{
 [HttpGet("calcular")] public ActionResult<object> Calcular([FromQuery] decimal subtotal)=>subtotal<0?BadRequest(new{mensaje="El subtotal no puede ser negativo."}):Ok(new{subtotal,total=pricing.Calculate(subtotal)});
}
