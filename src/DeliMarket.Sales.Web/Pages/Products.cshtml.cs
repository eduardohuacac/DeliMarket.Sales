using DeliMarket.Sales.Web.Models;
using DeliMarket.Sales.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DeliMarket.Sales.Web.Pages;

public class ProductsModel : PageModel
{
    private readonly ApiService _apiService;

    public ProductsModel(ApiService apiService)
    {
        _apiService = apiService;
    }

    public List<ProductDto> Products { get; set; } = new();

    [BindProperty]
    public ProductDto ProductForm { get; set; } = new();

    private bool EnsureAuthenticated()
    {
        var token = HttpContext.Session.GetString("JwtToken");
        if (string.IsNullOrEmpty(token)) return false;
        _apiService.SetToken(token);
        return true;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        if (!EnsureAuthenticated()) return RedirectToPage("/Login");

        var products = await _apiService.GetAsync<List<ProductDto>>("api/products");
        Products = products ?? new List<ProductDto>();

        return Page();
    }

    // ✅ Crear o Actualizar
    public async Task<IActionResult> OnPostSaveAsync()
    {
        if (!EnsureAuthenticated()) return RedirectToPage("/Login");

        if (ProductForm.Id == 0)
        {
            await _apiService.PostAsync("api/products", ProductForm);
        }
        else
        {
            await _apiService.PutAsync($"api/products/{ProductForm.Id}", ProductForm);
        }

        return RedirectToPage();
    }

    // ✅ Eliminar
    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        if (!EnsureAuthenticated()) return RedirectToPage("/Login");

        await _apiService.DeleteAsync($"api/products/{id}");

        return RedirectToPage();
    }
}