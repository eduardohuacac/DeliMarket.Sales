using DeliMarket.Sales.Application.Interface.Persistence;
using DeliMarket.Sales.Services.gRPC.Commons.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/controller")]
public class AuthController : ControllerBase
{
    private readonly ITokenService _tokenService;
    private readonly IUserRepository _userRepository;

    public AuthController(ITokenService tokenService, IUserRepository userRepository)
    {
        _tokenService = tokenService;
        _userRepository = userRepository;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var user = _userRepository.GetByUsernameAsync(request.Username).Result;

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return Unauthorized(new LoginResponse
            {
                IsSuccess = false,
                Message = "Credenciales inválidas"
            });

        var token = _tokenService.GenerateToken(
                        user.Username, user.Role);

        return Ok(new LoginResponse
        {
            IsSuccess = true,
            Token = token,
            Message = "Autenticación exitosa",
            ExpiresAt = DateTime.UtcNow.AddHours(8)
        });
    }
}