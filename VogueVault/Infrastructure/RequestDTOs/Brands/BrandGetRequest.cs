using System;
using VogueVault.Infrastructure.RequestDTOs.Shared;

namespace VogueVault.Infrastructure.RequestDTOs.Brand;

public class BrandGetRequest : BaseGetRequest
{
    public BrandGetFilterRequest Filter { get; set; }
}
