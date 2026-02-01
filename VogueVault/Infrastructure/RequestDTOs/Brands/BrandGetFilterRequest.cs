using System;

namespace VogueVault.Infrastructure.RequestDTOs.Brand;

public class BrandGetFilterRequest
{
    public string Name { get; set; }

    public string Country { get; set; }

    public int? EstablishedYear { get; set; }

    public bool? IsLuxury { get; set; }
}
