using System;

namespace VogueVault.Infrastructure.RequestDTOs.Category;

public class CategoryGetFilterRequest
{
    public string Name { get; set; }
    public bool? IsSeasonal { get; set; }
}
