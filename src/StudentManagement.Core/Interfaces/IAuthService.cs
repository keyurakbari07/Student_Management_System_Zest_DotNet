using System.Threading.Tasks;
using StudentManagement.Core.DTOs;

namespace StudentManagement.Core.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto?> LoginAsync(LoginDto loginDto);
        Task<UserDto> RegisterAsync(RegisterDto registerDto);
    }
}
