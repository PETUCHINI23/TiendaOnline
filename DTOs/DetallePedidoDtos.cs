using TiendaOnlineAPI.DTOs;
namespace TiendaOnlineAPI.DTOs;
public record DetallePedidoReadDto(int Id,int PedidoId,int ProductoId,int Cantidad,decimal PrecioUnitario) : IHasId;
public record DetallePedidoCreateDto(int PedidoId,int ProductoId,int Cantidad,decimal PrecioUnitario);
public record DetallePedidoUpdateDto(int PedidoId,int ProductoId,int Cantidad,decimal PrecioUnitario);