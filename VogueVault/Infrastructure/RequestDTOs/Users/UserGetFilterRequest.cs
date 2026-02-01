using System;

namespace VogueVault.Infrastructure.RequestDTOs.Users;

public class UserGetFilterRequest
{
    public string Username { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
}
