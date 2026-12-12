using Service.Kanban.Study.BuildingBlocks.Application.Validation;
using FluentValidation;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.CadastrarConta;

internal sealed class CadastrarContaCommandValidator : AbstractValidator<CadastrarContaCommand>
{
    public CadastrarContaCommandValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(command => command.Nome)
            .NotEmpty().WithMessage("O nome deve ter entre 2 e 80 caracteres.")
            .MinimumLength(2).WithMessage("O nome deve ter entre 2 e 80 caracteres.")
            .MaximumLength(80).WithMessage("O nome deve ter entre 2 e 80 caracteres.")
            .WithoutControlCharacters().WithMessage("O nome não pode ter quebras de linha nem caracteres de controle.");
        RuleFor(command => command.Email)
            .NotEmpty().WithMessage("Informe um e-mail válido.")
            .MaximumLength(254).WithMessage("Informe um e-mail válido.")
            .WithoutControlCharacters().WithMessage("Informe um e-mail válido.")
            .EmailAddress().WithMessage("Informe um e-mail válido.");
        RuleFor(command => command.Senha)
            .NotEmpty().WithMessage("Informe a senha.")
            .MinimumLength(8).WithMessage("A senha deve ter entre 8 e 128 caracteres.")
            .MaximumLength(128).WithMessage("A senha deve ter entre 8 e 128 caracteres.");
    }
}
