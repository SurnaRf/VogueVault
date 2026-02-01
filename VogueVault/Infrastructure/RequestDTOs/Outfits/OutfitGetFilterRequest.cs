using System;

namespace VogueVault.Infrastructure.RequestDTOs.Outfits;

public class OutfitGetFilterRequest
{
    public string Name { get; set; }
    public string Description { get; set; }

    public int? UserId { get; set; }
}
