using TiendaOnlineAPI.DTOs;
namespace TiendaOnlineAPI.DTOs;
public record PedidoReadDto(int Id,int UsuarioId,DateTime Fecha,string Estado,decimal Total) : IHasId;
public record PedidoCreateDto(int UsuarioId,string Estado,decimal Total);
public record PedidoUpdateDto(int UsuarioId,string Estado,decimal Total);