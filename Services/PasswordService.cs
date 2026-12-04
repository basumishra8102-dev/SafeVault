
using Microsoft.AspNetCore.Identity;
using SafeVault.Models;

namespace SafeVault.Services;

public class PasswordService
{
    private readonly PasswordHasher<User> _hasher = new();

    // Generate a secure password hash
    public string HashPassword(User user, string password)
    {
        return _hasher.HashPassword(user, password);
    }

    // Verify the entered password
    public bool VerifyPassword(User user, string password)
    {
        var result = _hasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            password);

        return result != PasswordVerificationResult.Failed;
    }
}
