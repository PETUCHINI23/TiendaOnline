using Microsoft.AspNetCore.Mvc; using TiendaOnlineAPI.External;
namespace TiendaOnlineAPI.Controllers;
[ApiController,Route("api/externo")]
public class ExternalController(ExternalCatalogService catalog):ControllerBase{
 [HttpGet("producto/{id:int}")] public async Task<IActionResult> GetProduct(int id,CancellationToken ct){var result=await catalog.GetExternalProductAsync(id,ct);return result is null?NotFound(new{mensaje="No se encontró el producto externo."}):Ok(result.Value);}
}
