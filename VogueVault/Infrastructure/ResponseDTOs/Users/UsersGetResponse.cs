using System;
using Common.Entities;
using VogueVault.Infrastructure.ResponseDTOs.Shared;
using VogueVault.Infrastructure.RequestDTOs.Users;


namespace VogueVault.Infrastructure.ResponseDTOs.Users;

public class UsersGetResponse : BaseGetResponse<User>
{
    public UserGetFilterRequest Filter { get; set; }

}
