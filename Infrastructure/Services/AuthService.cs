using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using asme.Application.DTOs;
using asme.Application.Interfaces;
using asme.Domain.Interfaces;

namespace asme.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAdminRepository _adminRepository;
        private readonly IConfiguration _configuration;

        public AuthService(IAdminRepository adminRepository, IConfiguration configuration)
        {
            _adminRepository = adminRepository;
            _configuration = configuration;
        }

        public async Task<TokenResponseDto?> AuthenticateAsync(LoginRequestDto loginRequest)
        {
            if (string.IsNullOrEmpty(loginRequest.Email) || string.IsNullOrEmpty(loginRequest.Password))
                return null;

            if (loginRequest.Role != "Admin" && loginRequest.Role != "SuperAdmin")
                return null; // Force "Admin" rule

            var admin = await _adminRepository.GetAdminByEmailAsync(loginRequest.Email);

            if (admin == null || !BCrypt.Net.BCrypt.Verify(loginRequest.Password, admin.PasswordHash))
                return null;

            // Generate token
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"] ?? "super_secret_key_needs_to_be_long_123!");

            var claims = new System.Collections.Generic.List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, admin.Id.ToString()),
                new Claim(ClaimTypes.Email, admin.Email),
                new Claim(ClaimTypes.Name, admin.Name)
            };

            claims.Add(new Claim(ClaimTypes.Role, "Admin"));
            if (admin.IsSuperAdmin)
            {
                claims.Add(new Claim(ClaimTypes.Role, "SuperAdmin"));
            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(2),
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return new TokenResponseDto
            {
                Token = tokenHandler.WriteToken(token),
                Expiration = tokenDescriptor.Expires.Value
            };
        }

        public Task<string> HashPasswordAsync(string plainText)
        {
            return Task.FromResult(BCrypt.Net.BCrypt.HashPassword(plainText));
        }
    }
}