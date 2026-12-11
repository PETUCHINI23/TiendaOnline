using FluentValidation; using TiendaOnlineAPI.DTOs;
namespace TiendaOnlineAPI.Validators;
public class UsuarioUpdateValidator:AbstractValidator<UsuarioUpdateDto>{public UsuarioUpdateValidator(){RuleFor(x=>x.Nombre).NotEmpty().MaximumLength(100).WithMessage("El nombre es obligatorio.");RuleFor(x=>x.Email).NotEmpty().EmailAddress().MaximumLength(150).WithMessage("Ingresa un correo válido.");}}