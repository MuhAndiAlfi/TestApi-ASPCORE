using Test_Api.Models;

namespace Test_Api.Services
{
    public interface IAuthService
    {
        Task<(bool IsSuccess, string? ErrorMessage, User? User)> RegisterAsync(RegisterRequest request);
        Task<(bool IsSuccess, string? ErrorMessage, object? ResponseData)> LoginAsync(LoginRequest request);
    }
}
