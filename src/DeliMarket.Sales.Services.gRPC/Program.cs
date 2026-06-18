using Delimarket.Sales.Services.gRPC.Services;
using DeliMarket.Sales.Application.Interface.Persistence;
using DeliMarket.Sales.Application.UseCases;
using DeliMarket.Sales.Persistence;
using DeliMarket.Sales.Services.gRPC;
using DeliMarket.Sales.Services.gRPC.Commons.Auth;
using DeliMarket.Sales.Services.gRPC.Events;
using DeliMarket.Sales.Services.gRPC.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Reflection;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls();

builder.Services.AddGrpc(options =>
{
    options.Interceptors.Add<AuthInterceptor>();
});
builder.Services.AddGrpcReflection();

builder.Services.AddPersistenceService(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.AddPresentationServices();
builder.Services.AddScoped<IUserRepository, UserRepository>();

// ✅ ListenAnyIP para que funcione dentro de Docker
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(5221, lo =>
        lo.Protocols = HttpProtocols.Http1AndHttp2);

    options.ListenAnyIP(5222, lo =>
        lo.Protocols = HttpProtocols.Http2);
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "DeliMarket Sales API",
        Version = "v1",
        Description = "API de gestión de ventas en minimarket"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingrese el Token JWT"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme {
                Reference = new OpenApiReference {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFile));
});

var jwtSettings = builder.Configuration
    .GetSection("JwtSettings")
    .Get<JwtSettings>()!;

builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("JwtSettings"));
builder.Services.AddScoped<ITokenService, TokenService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings.SecretKey))
        };
    });

builder.Services.AddAuthorization();

// ✅ Primero configura el comportamiento, LUEGO registra el servicio
builder.Services.Configure<HostOptions>(options =>
{
    options.BackgroundServiceExceptionBehavior = BackgroundServiceExceptionBehavior.Ignore;
});

// Después registra RabbitMQ
builder.Services.AddSingleton<IEventPublisher, RabbitMQEventPublisher>();
builder.Services.AddHostedService<RabbitMQEventConsumer>();
var app = builder.Build();

// ✅ Swagger siempre activo (no solo en Development)
app.UseSwagger();
app.UseSwaggerUI(c =>
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Delimarket Sales V1"));

app.UseAuthentication();
app.UseAuthorization();

app.MapGrpcService<ProductService>();
app.MapGrpcService<SaleService>();
app.MapGrpcService<SupplierService>();

app.MapControllers();
app.MapGet("/", () => "Delimarket Sales gRPC Service");
app.MapGrpcReflectionService();

app.Run();