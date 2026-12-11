using FluentValidation;

namespace Service.Kanban.Study.Modules.Catalog.Application.Products.ChangeProductPrice;

internal sealed class ChangeProductPriceCommandValidator : AbstractValidator<ChangeProductPriceCommand>
{
    public ChangeProductPriceCommandValidator()
    {
        RuleFor(command => command.ProductId).NotEmpty().WithMessage("Product id is required.");
        RuleFor(command => command.PriceCurrency).NotEmpty().Length(3).WithMessage("Currency must have 3 letters.");
    }
}
