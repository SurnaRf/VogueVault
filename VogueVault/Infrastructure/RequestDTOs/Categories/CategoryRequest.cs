using System;

namespace VogueVault.Infrastructure.RequestDTOs.Category;

public class CategoryRequest
{
    public string Name { get; set; }
    public bool IsSeasonal { get; set; }
}
