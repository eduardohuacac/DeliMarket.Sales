using DeliMarket.Sales.Web.Models;
using DeliMarket.Sales.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace DeliMarket.Sales.Web.Pages;

public class LoginModel : PageModel
{
    private readonly ApiService _apiService;

    public LoginModel(ApiService apiService)
    {
        _apiService = apiService;
    }

    [BindProperty]
    public LoginRequest LoginRequest { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        var response = await _apiService.PostAsync("api/controller/login", LoginRequest);

        if (!response.IsSuccessStatusCode)
        {
            ErrorMessage = "Usuario o contraseña incorrectos.";
            return Page();
        }

        var json = await response.Content.ReadAsStringAsync();
        var loginResponse = JsonSerializer.Deserialize<LoginResponse>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (loginResponse is null || !loginResponse.IsSuccess)
        {
            ErrorMessage = loginResponse?.Message ?? "Error al iniciar sesión.";
            return Page();
        }

        // Guarda el token en sesión
        HttpContext.Session.SetString("JwtToken", loginResponse.Token);
        HttpContext.Session.SetString("Username", LoginRequest.Username);

        return RedirectToPage("/Products");
    }
}
