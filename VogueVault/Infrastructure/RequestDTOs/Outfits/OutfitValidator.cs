using System;
using FluentValidation;

namespace VogueVault.Infrastructure.RequestDTOs.Outfits;

public class OutfitValidator : AbstractValidator<OutfitRequest>
{
    public OutfitValidator()
    {
        RuleFor(i => i.Name)
            .NotEmpty().WithMessage("Outfit name is required")
            .MinimumLength(2).WithMessage("Name must be at least 2 characters long");

        RuleFor(i => i.Description)
            .NotEmpty().WithMessage("Description is required")
            .MinimumLength(5).WithMessage("Description must be at least 5 characters long");

    }
}
