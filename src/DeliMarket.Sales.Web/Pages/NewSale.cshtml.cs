using DeliMarket.Sales.Web.Models;
using DeliMarket.Sales.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace DeliMarket.Sales.Web.Pages;

public class NewSaleModel : PageModel
{
    private readonly ApiService _apiService;

    public NewSaleModel(ApiService apiService)
    {
        _apiService = apiService;
    }

    public List<ProductDto> Products { get; set; } = new();
    public List<CartItem> Cart { get; set; } = new();
    public double Total => Cart.Sum(c => c.Subtotal);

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

        // Carga el carrito desde sesión
        var cartJson = HttpContext.Session.GetString("Cart");
        if (!string.IsNullOrEmpty(cartJson))
            Cart = JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new();

        return Page();
    }

    // Agregar producto al carrito
    public async Task<IActionResult> OnPostAddToCartAsync(int productId, int quantity)
    {
        if (!EnsureAuthenticated()) return RedirectToPage("/Login");

        var cartJson = HttpContext.Session.GetString("Cart");
        Cart = string.IsNullOrEmpty(cartJson)
            ? new List<CartItem>()
            : JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new();

        var products = await _apiService.GetAsync<List<ProductDto>>("api/products");
        var product = products?.FirstOrDefault(p => p.Id == productId);

        if (product != null)
        {
            var existing = Cart.FirstOrDefault(c => c.ProductId == productId);
            if (existing != null)
                existing.Quantity += quantity;
            else
                Cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.ProductName,
                    Price = product.Price,
                    Quantity = quantity
                });

            HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(Cart));
        }

        return RedirectToPage();
    }

    // Quitar producto del carrito
    public IActionResult OnPostRemoveFromCart(int productId)
    {
        var cartJson = HttpContext.Session.GetString("Cart");
        Cart = string.IsNullOrEmpty(cartJson)
            ? new List<CartItem>()
            : JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new();

        Cart.RemoveAll(c => c.ProductId == productId);
        HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(Cart));

        return RedirectToPage();
    }

    // Pago en efectivo
    public async Task<IActionResult> OnPostCashAsync()
    {
        if (!EnsureAuthenticated()) return RedirectToPage("/Login");

        var cartJson = HttpContext.Session.GetString("Cart");
        Cart = string.IsNullOrEmpty(cartJson)
            ? new List<CartItem>()
            : JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new();

        if (!Cart.Any()) return RedirectToPage();

        var sale = new
        {
            Id = 0,
            MontoTotal = Total,
            TipoVenta = 0, // Contado
            FechaVenta = DateTime.UtcNow
        };

        await _apiService.PostAsync("api/sales", sale);

        // Limpia el carrito
        HttpContext.Session.Remove("Cart");

        TempData["Success"] = "Venta registrada exitosamente en efectivo.";
        return RedirectToPage("/Sales");
    }
    public async Task<IActionResult> OnPostNiubizAsync()
    {
        if (!EnsureAuthenticated()) return RedirectToPage("/Login");

        var cartJson = HttpContext.Session.GetString("Cart");
        Cart = string.IsNullOrEmpty(cartJson)
            ? new List<CartItem>()
            : JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new();

        if (!Cart.Any()) return RedirectToPage();

        // Guardamos el total en sesión para usarlo en el pago
        HttpContext.Session.SetString("PendingTotal", Total.ToString());

        return RedirectToPage("/NiubizCheckout");
    }
}