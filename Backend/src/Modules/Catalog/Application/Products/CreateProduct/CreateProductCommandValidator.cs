using FluentValidation;

namespace Service.Kanban.Study.Modules.Catalog.Application.Products.CreateProduct;

/// Validators check the shape of the input (required, lengths). Business invariants live in the domain as rules.
internal sealed class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(command => command.Sku).NotEmpty().WithMessage("SKU is required.");
        RuleFor(command => command.Name).NotEmpty().MaximumLength(200).WithMessage("Name is required (max 200 characters).");
        RuleFor(command => command.PriceCurrency).NotEmpty().Length(3).WithMessage("Currency must have 3 letters.");
    }
}
