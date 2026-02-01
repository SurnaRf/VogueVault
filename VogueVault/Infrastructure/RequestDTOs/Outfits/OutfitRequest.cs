using System;
using System.Collections.Generic;
using VogueVault.Infrastructure.RequestDTOs.OutfitItems;

namespace VogueVault.Infrastructure.RequestDTOs.Outfits;

public class OutfitRequest
{
    public string Name { get; set; }
    public string Description { get; set; }

    public List<OutfitItemRequest> OutfitItems { get; set; } = new();

}
