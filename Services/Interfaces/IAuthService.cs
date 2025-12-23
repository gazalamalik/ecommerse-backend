using GlamoraAPI.Models;
using GlamoraAPI.Models.Dtos;

namespace GlamoraAPI.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResult> RegisterAsync(RegisterDto dto);
        Task<AuthResult> LoginAsync(LoginDto dto);

        Task<AuthResult> GetProfileAsync(int id);       

    }
}
