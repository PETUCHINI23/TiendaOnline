using System.Text.Json;
namespace TiendaOnlineAPI.External;
public class ExternalCatalogService(HttpClient http){
 public async Task<JsonElement?> GetExternalProductAsync(int id,CancellationToken ct=default){using var response=await http.GetAsync($"products/{id}",ct);if(!response.IsSuccessStatusCode)return null;await using var stream=await response.Content.ReadAsStreamAsync(ct);return await JsonSerializer.DeserializeAsync<JsonElement>(stream,cancellationToken:ct);}
}
