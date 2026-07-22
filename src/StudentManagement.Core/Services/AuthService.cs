using System;
using System.Threading.Tasks;
using StudentManagement.Core.DTOs;
using StudentManagement.Core.Entities;
using StudentManagement.Core.Exceptions;
using StudentManagement.Core.Interfaces;

namespace StudentManagement.Core.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;

        public AuthService(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            ITokenService tokenService)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }

        public async Task<LoginResponseDto?> LoginAsync(LoginDto loginDto)
        {
            var user = await _userRepository.GetByUsernameAsync(loginDto.Username.Trim())
                ?? throw new BadRequestException("Invalid username or password.");

            var isPasswordValid = _passwordHasher.VerifyPassword(loginDto.Password, user.PasswordHash);
            if (!isPasswordValid)
            {
                throw new BadRequestException("Invalid username or password.");
            }

            var token = _tokenService.GenerateToken(user);

            return new LoginResponseDto
            {
                Token = token,
                User = new UserDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    Role = user.Role
                }
            };
        }

        public async Task<UserDto> RegisterAsync(RegisterDto registerDto)
        {
            if (await _userRepository.UsernameExistsAsync(registerDto.Username.Trim()))
            {
                throw new BadRequestException($"Username '{registerDto.Username}' is already taken.");
            }

            if (await _userRepository.EmailExistsAsync(registerDto.Email.Trim().ToLower()))
            {
                throw new BadRequestException($"Email '{registerDto.Email}' is already registered.");
            }

            var user = new User
            {
                Username = registerDto.Username.Trim(),
                Email = registerDto.Email.Trim().ToLower(),
                PasswordHash = _passwordHasher.HashPassword(registerDto.Password),
                Role = "User",
                CreatedDate = DateTime.UtcNow
            };

            var createdUser = await _userRepository.AddAsync(user);

            return new UserDto
            {
                Id = createdUser.Id,
                Username = createdUser.Username,
                Email = createdUser.Email,
                Role = createdUser.Role
            };
        }
    }
}
