using TiendaOnlineAPI.DTOs;
namespace TiendaOnlineAPI.DTOs;
public record CategoriaReadDto(int Id,string Nombre,string? Descripcion) : IHasId;
public record CategoriaCreateDto(string Nombre,string? Descripcion);
public record CategoriaUpdateDto(string Nombre,string? Descripcion);