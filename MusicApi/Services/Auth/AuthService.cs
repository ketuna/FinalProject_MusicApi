using FinalProject.Dtos;
using FinalProject.Entities;
using FinalProject.Repositorys;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace FinalProject.Services
{
    public class AuthService : IAuthService
    {
        private readonly IRepository<User> _userRepository;
        private readonly JwtService _jwtService;

        public AuthService(IRepository<User> userRepository, JwtService jwtService)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
        }

        public async Task<string?> LoginAsync(LoginDto dto)
        {
            var user = await _userRepository.Query().FirstOrDefaultAsync(u => u.Username == dto.Username);
            if (user == null)
            return null;
            bool ok = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
            if (!ok)
            return null;
            return _jwtService.GenerateToken(user);
        }

        public async Task<bool> RegisterAsync(RegisterDto dto)
        {
            var existing = await _userRepository.Query().FirstOrDefaultAsync(u => u.Username == dto.Username);
            if (existing != null)
            return false;
            var user = new User
            {
                Username = dto.Username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();
        return true;
        }
    }
}