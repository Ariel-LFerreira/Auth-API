using AuthApi.DTOs;
using AuthApi.Models;
using AuthApi.Repositories.Interfaces;
using AuthApi.Security;
using AuthApi.Services.Interfaces;

namespace AuthApi.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _repo;
    private readonly JwtService _jwt;

    public AuthService(IUserRepository repo, JwtService jwt)
    {
        _repo = repo;
        _jwt = jwt;
    }

    public async Task Register(RegisterDto dto)
    {
        var hash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

        var user = new User
        {
            Name = dto.Name,
            Email = dto.Email,
            PasswordHash = hash
        };

        await _repo.Add(user);
    }

    public async Task<AuthResponseDto> Login(LoginDto dto)
    {
        var user = await _repo.GetByEmail(dto.Email);

        if (user == null)
            throw new Exception("Usuário não encontrado");

        if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            throw new Exception("Senha inválida");

        var token = _jwt.GenerateToken(user);

        return new AuthResponseDto
        {
            Token = token,
            Email = user.Email
        };
    }
}