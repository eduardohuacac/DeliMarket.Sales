using DeliMarket.Sales.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// 👇 Cliente HTTP para consumir la API de DeliMarket
builder.Services.AddHttpClient("DeliMarketApi", client =>
{
    client.BaseAddress = new Uri("http://127.0.0.1:7390/");
});

// 👇 Servicios para consumir la API y manejar sesión/token
builder.Services.AddScoped<ApiService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSession();
builder.Services.AddScoped<NiubizService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession(); // 👈 antes de Authorization

app.UseAuthorization();

app.MapRazorPages();

app.MapGet("/", () => Results.Redirect("/Login"));

app.Run();
