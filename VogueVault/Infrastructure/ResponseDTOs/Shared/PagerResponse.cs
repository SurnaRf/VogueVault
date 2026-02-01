using System;
using VogueVault.Infrastructure.RequestDTOs.Shared;

namespace VogueVault.Infrastructure.ResponseDTOs.Shared;

public class PagerResponse : PagerRequest
{
    public int Count { get; set; }
}
