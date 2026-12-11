
using RestaurantManagement.Core.DTOs.Auth;

namespace RestaurantManagement.Core.Interfaces.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(
            RegisterDto dto,
            CancellationToken cancellationToken = default);

        Task<AuthResponseDto> LoginAsync(
            LoginDto dto,
            CancellationToken cancellationToken = default);

        Task<AuthResponseDto> RefreshTokenAsync(
            RefreshTokenRequestDto dto,
            CancellationToken cancellationToken = default);
    }
}
