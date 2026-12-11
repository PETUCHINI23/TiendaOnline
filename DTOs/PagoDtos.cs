using TiendaOnlineAPI.DTOs;
namespace TiendaOnlineAPI.DTOs;
public record PagoReadDto(int Id,int PedidoId,string Metodo,decimal Monto,DateTime Fecha,string Estado) : IHasId;
public record PagoCreateDto(int PedidoId,string Metodo,decimal Monto,string Estado);
public record PagoUpdateDto(int PedidoId,string Metodo,decimal Monto,string Estado);