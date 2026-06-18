using DeliMarket.Sales.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DeliMarket.Sales.Web.Pages;

public class NiubizCheckoutModel : PageModel
{
    private readonly NiubizService _niubizService;
    private readonly IConfiguration _config;

    public NiubizCheckoutModel(NiubizService niubizService, IConfiguration config)
    {
        _niubizService = niubizService;
        _config = config;
    }

    public string SessionKey { get; set; } = string.Empty;
    public string MerchantId { get; set; } = string.Empty;
    public double Amount { get; set; }
    public string CheckoutScriptUrl { get; set; } = string.Empty;

    public async Task<IActionResult> OnGetAsync()
    {
        var token = HttpContext.Session.GetString("JwtToken");
        if (string.IsNullOrEmpty(token)) return RedirectToPage("/Login");

        var totalStr = HttpContext.Session.GetString("PendingTotal");
        if (string.IsNullOrEmpty(totalStr)) return RedirectToPage("/NewSale");

        Amount = double.Parse(totalStr);
        MerchantId = _config["Niubiz:MerchantId"]!;

        var securityToken = await _niubizService.GetSecurityTokenAsync();
        if (securityToken == null)
        {
            TempData["Error"] = "No se pudo conectar con Niubiz.";
            return RedirectToPage("/NewSale");
        }

        var sessionKey = await _niubizService.GetSessionKeyAsync(securityToken, Amount);
        if (sessionKey == null)
        {
            TempData["Error"] = "No se pudo crear la sesión de pago.";
            return RedirectToPage("/NewSale");
        }

        SessionKey = sessionKey;
        CheckoutScriptUrl = _config["Niubiz:UrlCheckoutScript"]!;
        return Page();
    }
}