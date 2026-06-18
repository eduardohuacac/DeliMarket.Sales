using DeliMarket.Sales.Web.Models;
using DeliMarket.Sales.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DeliMarket.Sales.Web.Pages;

public class SalesModel : PageModel
{
    private readonly ApiService _apiService;

    public SalesModel(ApiService apiService)
    {
        _apiService = apiService;
    }

    public List<SaleDto> Sales { get; set; } = new();

    public async Task<IActionResult> OnGetAsync()
    {
        var token = HttpContext.Session.GetString("JwtToken");
        if (string.IsNullOrEmpty(token)) return RedirectToPage("/Login");

        _apiService.SetToken(token);

        var sales = await _apiService.GetAsync<List<SaleDto>>("api/sales");
        Sales = sales ?? new List<SaleDto>();

        return Page();
    }

    // Helper para mostrar el tipo de venta en texto
    public static string GetTipoVentaTexto(int tipo) => tipo switch
    {
        0 => "Contado",
        1 => "Crédito",
        2 => "Online",
        _ => "Desconocido"
    };
}