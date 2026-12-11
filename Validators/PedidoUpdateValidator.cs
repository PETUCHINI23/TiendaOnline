using FluentValidation; using TiendaOnlineAPI.DTOs;
namespace TiendaOnlineAPI.Validators;
public class PedidoUpdateValidator:AbstractValidator<PedidoUpdateDto>{public PedidoUpdateValidator(){RuleFor(x=>x.UsuarioId).GreaterThan(0).WithMessage("Usuario inválido.");RuleFor(x=>x.Estado).NotEmpty().MaximumLength(30);RuleFor(x=>x.Total).GreaterThanOrEqualTo(0);}}