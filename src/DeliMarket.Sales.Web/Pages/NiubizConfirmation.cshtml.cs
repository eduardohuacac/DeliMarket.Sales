using DeliMarket.Sales.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DeliMarket.Sales.Web.Pages;

public class NiubizConfirmationModel : PageModel
{
    private readonly ApiService _apiService;

    public NiubizConfirmationModel(ApiService apiService)
    {
        _apiService = apiService;
    }

    public string Message { get; set; } = string.Empty;
    public bool IsSuccess { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var token = HttpContext.Session.GetString("JwtToken");
        if (string.IsNullOrEmpty(token)) return RedirectToPage("/Login");

        _apiService.SetToken(token);

        var totalStr = HttpContext.Session.GetString("PendingTotal");

        // Registra la venta como Online
        if (!string.IsNullOrEmpty(totalStr))
        {
            var sale = new
            {
                Id = 0,
                MontoTotal = double.Parse(totalStr),
                TipoVenta = 2, // Online
                FechaVenta = DateTime.UtcNow
            };

            var response = await _apiService.PostAsync("api/sales", sale);
            IsSuccess = response.IsSuccessStatusCode;
            Message = IsSuccess
                ? "¡Pago con tarjeta exitoso! Venta registrada."
                : "Hubo un problema al registrar la venta.";
        }

        HttpContext.Session.Remove("Cart");
        HttpContext.Session.Remove("PendingTotal");

        return Page();
    }
}