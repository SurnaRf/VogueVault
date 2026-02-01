using System;
using Common.Entities;
using VogueVault.Infrastructure.RequestDTOs.Brand;
using VogueVault.Infrastructure.ResponseDTOs.Shared;

namespace VogueVault.Infrastructure.ResponseDTOs.Brands;

public class BrandGetResponse : BaseGetResponse<Brand>
{
    public BrandGetFilterRequest Filter { get; set; }
}