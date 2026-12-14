using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Clinic.API.Data;
using Clinic.API.Models.DTOs;
using Clinic.API.Models.Entities;
using Clinic.API.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Clinic.API.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IConfiguration _configuration;
    private readonly ApplicationDbContext _context;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration,
        ApplicationDbContext context)
    {
        _userManager = userManager;
        _configuration = configuration;
        _context = context;
    }

    public async Task<AuthResponse?> RegisterAsync(RegisterRequest request)
    {
        var existingUser = await _userManager.FindByEmailAsync(request.Email);

        if (existingUser != null)
            return null;

        var role = request.Role?.Trim();

        //Console.WriteLine("========== REGISTER DEBUG ==========");
        //Console.WriteLine($"Email: {request.Email}");
        //Console.WriteLine($"Role: {role}");
        //Console.WriteLine($"UIN: {request.Uin}");
        //Console.WriteLine($"CodSpec: {request.CodSpec}");
        //Console.WriteLine($"Address: {request.Address}");
        //Console.WriteLine("====================================");

        if (role != "User" && role != "Administrator")
        {
            throw new InvalidOperationException(
                "Невалидна роля. Позволени са User и Administrator.");
        }

        // Данни за лекар са задължителни само за User.
        if (role == "User")
        {
            if (string.IsNullOrWhiteSpace(request.Uin) ||
                string.IsNullOrWhiteSpace(request.CodSpec) ||
                string.IsNullOrWhiteSpace(request.Address))
            {
                throw new InvalidOperationException(
                    "За лекар са задължителни УИН, специалност и адрес.");
            }

            //Console.WriteLine("CREATING DOCTOR...");

            var uin = request.Uin.Trim();

            var existingUin = await _context.Doctors
                .AnyAsync(d => d.Uin == uin);

            if (existingUin)
            {
                throw new InvalidOperationException(
                    "Вече съществува лекар с този УИН.");
            }
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim()
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join("; ", result.Errors.Select(e => e.Description)));
        }

        var roleResult = await _userManager.AddToRoleAsync(user, role);

        if (!roleResult.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join("; ", roleResult.Errors.Select(e => e.Description)));
        }

        // При роля User автоматично създаваме лекар.
        if (role == "User")
        {
            var doctor = new Doctor
            {
                Name = $"{user.FirstName} {user.LastName}".Trim(),
                Uin = request.Uin!.Trim(),
                CodSpec = request.CodSpec!.Trim(),
                Address = request.Address!.Trim(),
                OwnerId = user.Id
            };

            _context.Doctors.Add(doctor);

            await _context.SaveChangesAsync();
        }

        // При Administrator не се създава Doctor.
        await transaction.CommitAsync();

        return await CreateAuthResponseAsync(user);
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user == null)
            return null;

        var validPassword = await _userManager.CheckPasswordAsync(
            user, request.Password);

        if (!validPassword)
            return null;

        return await CreateAuthResponseAsync(user);
    }

    private async Task<AuthResponse> CreateAuthResponseAsync(
        ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email ?? ""),
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.UserName ?? "")
        };

        claims.AddRange(roles.Select(role =>
            new Claim(ClaimTypes.Role, role)));

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

        var credentials = new SigningCredentials(
            key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(3),
            signingCredentials: credentials);

        return new AuthResponse
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            Email = user.Email ?? "",
            FirstName = user.FirstName ?? "",
            LastName = user.LastName ?? "",
            Roles = roles
        };
    }
}
