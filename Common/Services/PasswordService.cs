using System;
using Common.Entities;
using Microsoft.AspNetCore.Identity;

namespace Common.Services;

public class PasswordService
{
    private readonly PasswordHasher<User> hasher = new();

    public string HashPassword(User user, string password)
    {
        return hasher.HashPassword(user, password);
    }

    public bool VerifyPassword(User user, string hashedPassword, string password)
    {
        var result = hasher.VerifyHashedPassword(user, hashedPassword, password);
        return result == PasswordVerificationResult.Success;
    }
}
