using System;
using Common.Entities;
using VogueVault.Infrastructure.RequestDTOs.Category;
using VogueVault.Infrastructure.ResponseDTOs.Shared;

namespace VogueVault.Infrastructure.ResponseDTOs.Categories;

public class CategoryGetResponse : BaseGetResponse<Category>
{
    public CategoryGetFilterRequest Filter { get; set; }
}