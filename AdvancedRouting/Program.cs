using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Add MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Complex route: Products
app.MapControllerRoute(
    name: "products",
    pattern: "Products/{category}/{id:int}",
    defaults: new { controller = "Products", action = "Details" });

// Complex route: User Orders
app.MapControllerRoute(
    name: "userOrders",
    pattern: "Users/{username}/Orders",
    defaults: new { controller = "Users", action = "Orders" });

// Custom constraint (built-in GUID)
app.MapControllerRoute(
    name: "guidExample",
    pattern: "Docs/{docId:guid}",
    defaults: new { controller = "Docs", action = "Details" });

// Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
