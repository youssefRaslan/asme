using System.Threading.Tasks;
using asme.Application.DTOs;

namespace asme.Application.Interfaces
{
    public interface IAuthService
    {
        Task<TokenResponseDto?> AuthenticateAsync(LoginRequestDto loginRequest);
        Task<string> HashPasswordAsync(string plainText);
    }
}