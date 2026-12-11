using FluentValidation; using TiendaOnlineAPI.DTOs;
namespace TiendaOnlineAPI.Validators;
public class DetallePedidoUpdateValidator:AbstractValidator<DetallePedidoUpdateDto>{public DetallePedidoUpdateValidator(){RuleFor(x=>x.PedidoId).GreaterThan(0);RuleFor(x=>x.ProductoId).GreaterThan(0);RuleFor(x=>x.Cantidad).GreaterThan(0);RuleFor(x=>x.PrecioUnitario).GreaterThan(0);}}