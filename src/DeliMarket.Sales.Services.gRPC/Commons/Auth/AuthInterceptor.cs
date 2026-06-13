using Grpc.Core;
using Grpc.Core.Interceptors;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.Extensions.Options;

namespace DeliMarket.Sales.Services.gRPC.Commons.Auth
{
    public class AuthInterceptor : Interceptor
    {
        private readonly JwtSettings _settings;

        private readonly Dictionary<string, string> _rolesPorMetodo = new()
        {
            { "CreateOrder", "Admin" },
            { "CancelOrder", "Admin" },
            { "UpdateOrder", "Admin" }
        };
        private readonly ITokenService _tokenService;
        public AuthInterceptor(ITokenService tokenService, IOptions<JwtSettings> options)
        {
            _tokenService = tokenService;
            _settings = options.Value;
        }

        public override async Task<TResponse>
        UnaryServerHandler<TRequest, TResponse>(
            TRequest request,
        ServerCallContext context,
        UnaryServerMethod<TRequest, TResponse> continuation)
        {
            var authHeader = context.RequestHeaders
                .FirstOrDefault(h => h.Key == "authorization");

            if (authHeader is null || !authHeader.Value
                .StartsWith("Bearer ", StringComparison
                .OrdinalIgnoreCase))
                throw new RpcException(new Status(
                StatusCode.Unauthenticated,
                "Token JWT requerido"));

            var token = authHeader.Value["Bearer ".Length..];

            if (!_tokenService.ValidateToken(token))
                throw new RpcException(new Status(
                StatusCode.Unauthenticated,
                "Token JWT inválido o expirado"));

            // 🔹 Obtener claims (role)
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_settings.SecretKey);

            var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = _settings.Issuer,
                ValidateAudience = true,
                ValidAudience = _settings.Audience,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key)
            }, out SecurityToken validatedToken);

            var role = principal.FindFirst(ClaimTypes.Role)?.Value;

            var methodName = context.Method.ToLower();

            if (methodName.Contains("createorder") ||
                methodName.Contains("cancelorder") ||
                methodName.Contains("updateorder"))
            {
                if (role != "Admin")
                    throw new RpcException(new Status(
                        StatusCode.PermissionDenied,
                        "No tiene permisos para ejecutar esta operación"));
            }

            return await continuation(request, context);
        }

    }
}
