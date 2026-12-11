using TiendaOnlineAPI.DTOs;
namespace TiendaOnlineAPI.DTOs;
public record UsuarioReadDto(int Id,string Nombre,string Email,DateTime FechaRegistro) : IHasId;
public record UsuarioCreateDto(string Nombre,string Email,string Password);
public record UsuarioUpdateDto(string Nombre,string Email);