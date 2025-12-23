using GlamoraAPI.Data;
using GlamoraAPI.Models;
using GlamoraAPI.Models.Dtos;
using GlamoraAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;

    public AuthService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<AuthResult> RegisterAsync(RegisterDto dto)
    {
        // Check if email already exists
        var exists = await _context.Users.AnyAsync(u => u.Email == dto.Email);
        if (exists)
        {
            return new AuthResult
            {
                Success = false,
                Message = "Email already registered"
            };
        }

        // Create new user
        var user = new User
        {
            UserName = dto.UserName,
            Email = dto.Email,
            Mobile = dto.Mobile,
            Gender = dto.Gender,
            DateOfBirth = dto.DateOfBirth,
            Password = BCrypt.Net.BCrypt.HashPassword(dto.Password)
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return new AuthResult
        {
            Success = true,
            Message = "User registered successfully",
            UserId = user.UserId
        };
    }

    public async Task<AuthResult> LoginAsync(LoginDto dto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
        //check email registered or not 
        if (user == null)
        {
            return new AuthResult
            {
                Success = false,
                Message = "Email not registered Please sign up"
            };
        }

        //check password is matched or not 
        if (user != null && !BCrypt.Net.BCrypt.Verify(dto.Password, user.Password))
        {
            return new AuthResult
            {
                Success = false,
                Message = "Incorrect password"
            };
        } 

        return new AuthResult
        {
            Success = true,
            Message = "Login successful",
            UserName = user.UserName,
            UserId = user.UserId
        };
    }

    public async Task<AuthResult> GetProfileAsync(int id)
    {
        // Check if email already exists
        var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == id);
        if (user == null)
        {
            return new AuthResult
            {
                Success = false,
                Message = "User Not Exists"
            };
        }
        // Return user profile data
        return new AuthResult
        {
            Success = true,
            Message = "Profile fetched successfully",
            Data = new
            {
                UserName = user.UserName,
                Email = user.Email,
                Mobile = user.Mobile,
                Gender = user.Gender,
                DateOfBirth = user.DateOfBirth?.ToString("yyyy-MM-dd")
            }
        };
    }


}
