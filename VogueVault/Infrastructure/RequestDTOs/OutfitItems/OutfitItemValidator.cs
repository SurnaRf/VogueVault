using System;
using FluentValidation;

namespace VogueVault.Infrastructure.RequestDTOs.OutfitItems;

public class OutfitItemValidator : AbstractValidator<OutfitItemRequest>
{
    public OutfitItemValidator()
    {
        RuleFor(i => i.ClothingItemId)
            .GreaterThan(0).WithMessage("Clothing item ID is required");
    }
}
