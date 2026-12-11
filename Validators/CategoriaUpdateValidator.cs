using FluentValidation; using TiendaOnlineAPI.DTOs;
namespace TiendaOnlineAPI.Validators;
public class CategoriaUpdateValidator:AbstractValidator<CategoriaUpdateDto>{public CategoriaUpdateValidator(){RuleFor(x=>x.Nombre).NotEmpty().MaximumLength(80).WithMessage("El nombre es obligatorio.");RuleFor(x=>x.Descripcion).MaximumLength(250).WithMessage("La descripción es demasiado larga.");}}