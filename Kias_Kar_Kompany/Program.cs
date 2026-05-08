using Kias_Kar_Kompany.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add database connection
builder.Services.AddDbContext<Kias_Kar_KompanyContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Kias_Kar_KompanyContext")));

// Add MVC services
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure error handling
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// Allows CSS, JS and images from wwwroot to load
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();