using System;
using VogueVault.Infrastructure.RequestDTOs.Shared;

namespace VogueVault.Infrastructure.RequestDTOs.Category;

public class CategoryGetRequest : BaseGetRequest
{
    public CategoryGetFilterRequest Filter { get; set; }
}
