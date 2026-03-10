using FinalProject.Dtos;

namespace FinalProject.Services
{
    public  interface IAuthService
    {
       Task<bool> RegisterAsync(RegisterDto dto);
       Task<string?> LoginAsync(LoginDto dto);
    }
}