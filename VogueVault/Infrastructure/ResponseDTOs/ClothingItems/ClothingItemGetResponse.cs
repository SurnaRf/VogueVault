using System;
using Common.Entities;
using VogueVault.Infrastructure.RequestDTOs.ClothingItems;
using VogueVault.Infrastructure.ResponseDTOs.Shared;

namespace VogueVault.Infrastructure.ResponseDTOs.ClothingItems;

public class ClothingItemGetResponse : BaseGetResponse<ClothingItem>
{
    public ClothingItemGetFilterRequest Filter { get; set; }
}
