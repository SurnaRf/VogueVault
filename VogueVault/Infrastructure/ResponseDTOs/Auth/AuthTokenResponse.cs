using System;

namespace VogueVault.Infrastructure.ResponseDTOs.Auth;

public class AuthTokenResponse
{
    public string Token { get; set; }
    public DateTime Expiration { get; set; }
    public int UserId { get; set; }
    public string Username { get; set; }
}
