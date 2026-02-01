using System;

namespace VogueVault.Infrastructure.RequestDTOs.ClothingItems;

public class ClothingItemGetFilterRequest
{
    public string Name { get; set; }
    public string Fit { get; set; }
    public string Color { get; set; }
    public string Material { get; set; }

    public int? BrandId { get; set; }
    public int? CategoryId { get; set; }
    public int? UserId { get; set; }
}
