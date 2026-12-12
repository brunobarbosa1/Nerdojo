using Service.Kanban.Study.BuildingBlocks.Application.Validation;
using FluentValidation;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.Entrar;

internal sealed class EntrarCommandValidator : AbstractValidator<EntrarCommand>
{
    public EntrarCommandValidator()
    {
        RuleFor(command => command.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Informe o e-mail.")
            .MaximumLength(254).WithMessage("Informe o e-mail.");
        RuleFor(command => command.Email).WithoutControlCharacters().WithMessage("Informe um e-mail válido.");
        RuleFor(command => command.Senha).NotEmpty().WithMessage("Informe a senha.");
        RuleFor(command => command.Senha).MaximumLength(128).WithMessage("A senha deve ter entre 8 e 128 caracteres.");
    }
}
