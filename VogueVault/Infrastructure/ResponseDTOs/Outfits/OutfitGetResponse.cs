using System;
using Common.Entities;
using VogueVault.Infrastructure.RequestDTOs.Outfits;
using VogueVault.Infrastructure.ResponseDTOs.Shared;

namespace VogueVault.Infrastructure.ResponseDTOs.Outfits;

public class OutfitGetResponse : BaseGetResponse<Outfit>
{
    public OutfitGetFilterRequest Filter { get; set; }
}