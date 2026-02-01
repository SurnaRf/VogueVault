using System;

namespace VogueVault.Infrastructure.RequestDTOs.Auth;

public class AuthTokenRequest
{
    public string Username { get; set; }
    public string Password { get; set; }
}
