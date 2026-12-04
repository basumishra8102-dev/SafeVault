
using Microsoft.EntityFrameworkCore;
using SafeVault.Data;
using SafeVault.Models;

namespace SafeVault.Services;

public class UserService
{
    private readonly AppDbContext _context;
    private readonly PasswordService _passwordService;

    public UserService(
        AppDbContext context,
        PasswordService passwordService)
    {
        _context = context;
        _passwordService = passwordService;
    }

    // Check whether username already exists
    public async Task<bool> UsernameExistsAsync(string username)
    {
        return await _context.Users
            .AnyAsync(u => u.Username == username);
    }

    // Check whether email already exists
    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _context.Users
            .AnyAsync(u => u.Email == email);
    }

    // Register a new user
    public async Task<User> RegisterAsync(RegisterRequest request)
    {
        var user = new User
        {
            Username = request.Username.Trim(),
            Email = request.Email.Trim(),
            Role = "User"
        };

        user.PasswordHash = _passwordService.HashPassword(
            user,
            request.Password);

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return user;
    }

    // Find user during login
    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Username == username);
    }

    // Verify password
    public bool VerifyPassword(User user, string password)
    {
        return _passwordService.VerifyPassword(user, password);
    }
}
