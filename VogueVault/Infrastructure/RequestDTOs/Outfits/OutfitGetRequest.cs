using System;
using VogueVault.Infrastructure.RequestDTOs.Shared;

namespace VogueVault.Infrastructure.RequestDTOs.Outfits;

public class OutfitGetRequest : BaseGetRequest
{
    public OutfitGetFilterRequest Filter { get; set; }
}
