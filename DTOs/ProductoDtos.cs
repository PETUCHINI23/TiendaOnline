using TiendaOnlineAPI.DTOs;
namespace TiendaOnlineAPI.DTOs;
public record ProductoReadDto(int Id,int CategoriaId,string Nombre,string? Descripcion,decimal Precio,int Stock,string? ImagenUrl) : IHasId;
public record ProductoCreateDto(int CategoriaId,string Nombre,string? Descripcion,decimal Precio,int Stock,string? ImagenUrl);
public record ProductoUpdateDto(int CategoriaId,string Nombre,string? Descripcion,decimal Precio,int Stock,string? ImagenUrl);