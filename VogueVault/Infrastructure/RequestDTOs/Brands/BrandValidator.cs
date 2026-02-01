using System;
using FluentValidation;

namespace VogueVault.Infrastructure.RequestDTOs.Brand;

public class BrandValidator : AbstractValidator<BrandRequest>
{
    public BrandValidator()
    {
        RuleFor(i => i.Name)
            .NotEmpty().WithMessage("Brand name is required")
            .MinimumLength(2).WithMessage("Brand name must be at least 2 characters long");

        RuleFor(i => i.Country)
            .NotEmpty().WithMessage("Country is required");

        RuleFor(i => i.EstablishedYear)
            .GreaterThan(1800).WithMessage("Established year must be after 1800")
            .LessThanOrEqualTo(DateTime.Now.Year)
            .WithMessage("Established year cannot be in the future");
    }
}
