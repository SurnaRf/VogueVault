using System;
using FluentValidation;

namespace VogueVault.Infrastructure.RequestDTOs.FavouriteItems;

public class FavouriteItemValidator : AbstractValidator<FavouriteItemRequest>
{
    public FavouriteItemValidator()
    {
        RuleFor(i => i.ClothingItemId)
            .GreaterThan(0).WithMessage("Clothing item ID is required");
    }
}
