using FluentValidation;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.Entrar;

internal sealed class EntrarCommandValidator : AbstractValidator<EntrarCommand>
{
    public EntrarCommandValidator()
    {
        RuleFor(command => command.Email).NotEmpty().MaximumLength(254).WithMessage("Informe o e-mail.");
        RuleFor(command => command.Senha).NotEmpty().MaximumLength(128).WithMessage("Informe a senha.");
    }
}
