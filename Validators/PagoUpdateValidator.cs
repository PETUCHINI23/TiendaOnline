using FluentValidation; using TiendaOnlineAPI.DTOs;
namespace TiendaOnlineAPI.Validators;
public class PagoUpdateValidator:AbstractValidator<PagoUpdateDto>{public PagoUpdateValidator(){RuleFor(x=>x.PedidoId).GreaterThan(0);RuleFor(x=>x.Metodo).NotEmpty().MaximumLength(40);RuleFor(x=>x.Monto).GreaterThan(0);RuleFor(x=>x.Estado).NotEmpty().MaximumLength(30);}}