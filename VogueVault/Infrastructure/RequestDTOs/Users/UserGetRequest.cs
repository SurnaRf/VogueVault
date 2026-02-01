using System;
using VogueVault.Infrastructure.RequestDTOs.Shared;

namespace VogueVault.Infrastructure.RequestDTOs.Users;

public class UserGetRequest : BaseGetRequest
{
    public UserGetFilterRequest Filter { get; set; }
}
