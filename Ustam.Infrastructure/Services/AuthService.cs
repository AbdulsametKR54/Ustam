using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Ustam.Application.DTOs;
using Ustam.Application.Interfaces;
using Ustam.Domain.Entities;
using Ustam.Infrastructure.Data;
namespace Ustam.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly UstamDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthService (UstamDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }
        
        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            // Email kontrolü
            if(await _context.Kullanicilar.AnyAsync(x=>x.Email==request.Email))
                throw new Exception("Bu email ile daha önce kayıt olunmuş.");

            // Şifreyi hashle
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Sifre);

            var yeniKullanici = new Kullanici
            {
                AdSoyad = request.AdSoyad,
                Email = request.Email,
                SifreHash = hashedPassword,
                Rol = request.Rol,
                IsActive = true
            };

            await _context.Kullanicilar.AddAsync(yeniKullanici);
            await _context.SaveChangesAsync();

            string token = GenerateJwtToken(yeniKullanici);

            return new AuthResponse
            {
                Token = token,
                KullaniciId = yeniKullanici.Id,
                Rol = yeniKullanici.Rol
            };
        }
        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            var kullanici = await _context.Kullanicilar
                .FirstOrDefaultAsync(x => x.Email == request.Email);
            if (kullanici == null)
                throw new Exception("Kullanıcı bulunamadı.");

            bool sifreDogruMu = BCrypt.Net.BCrypt.Verify(request.Sifre, kullanici.SifreHash);
            if (!sifreDogruMu)
                throw new Exception("Şifre yanlış.");

            string token = GenerateJwtToken(kullanici);

            return new AuthResponse
            {
                Token = token,
                KullaniciId = kullanici.Id,
                Rol = kullanici.Rol
            };
        }

        private string GenerateJwtToken(Kullanici kullanici)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, kullanici.Id.ToString()),
                new Claim(ClaimTypes.Role, kullanici.Rol),
                new Claim(ClaimTypes.Email, kullanici.Email)
            };


            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(12),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
