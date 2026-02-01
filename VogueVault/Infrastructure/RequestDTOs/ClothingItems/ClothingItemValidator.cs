using System;
using FluentValidation;

namespace VogueVault.Infrastructure.RequestDTOs.ClothingItems;

public class ClothingItemValidator : AbstractValidator<ClothingItemRequest>
{
    public ClothingItemValidator()
    {
        RuleFor(i => i.Name)
            .NotEmpty().WithMessage("Clothing item name is required")
            .MinimumLength(2).WithMessage("Name must be at least 2 characters long");

        RuleFor(i => i.Fit)
            .NotEmpty().WithMessage("Fit is required");

        RuleFor(i => i.Color)
            .NotEmpty().WithMessage("Color is required");

        RuleFor(i => i.Material)
            .NotEmpty().WithMessage("Material is required");

        RuleFor(i => i.BrandId)
            .GreaterThan(0).WithMessage("Brand is required");

        RuleFor(i => i.CategoryId)
            .GreaterThan(0).WithMessage("Category is required");

    }
}
