using System;
using FluentValidation;

namespace VogueVault.Infrastructure.RequestDTOs.Category;

public class CategoryValidator : AbstractValidator<CategoryRequest>
{
    public CategoryValidator()
    {
        RuleFor(i => i.Name)
            .NotEmpty().WithMessage("Category name is required")
            .MinimumLength(2).WithMessage("Category name must be at least 2 characters long");
    }
}
