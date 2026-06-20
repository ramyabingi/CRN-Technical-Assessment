using FluentValidation;
using ProductManagementAPI.Application.DTOs;

namespace ProductManagementAPI.Application.Validators
{
    public class ItemValidator : AbstractValidator<CreateItemDto>
    {
        public ItemValidator()
        {
            RuleFor(x => x.ProductId)
                .GreaterThan(0)
            .WithMessage("ProductId must be greater than 0");

            RuleFor(x => x.ItemName)
                .NotEmpty()
                 .WithMessage("Name is required");

            RuleFor(x => x.Quantity)
                .GreaterThan(0)
                 .WithMessage("Quantity must be greater than 0");
        }
    }
}