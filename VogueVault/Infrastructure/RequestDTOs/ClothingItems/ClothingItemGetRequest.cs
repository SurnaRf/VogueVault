using System;
using VogueVault.Infrastructure.RequestDTOs.Shared;

namespace VogueVault.Infrastructure.RequestDTOs.ClothingItems;

public class ClothingItemGetRequest : BaseGetRequest
{
    public ClothingItemGetFilterRequest Filter { get; set; }
}
