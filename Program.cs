using Microsoft.EntityFrameworkCore;
using POSCartApp.Data;
using POSCartApp.Repositories;

var builder = WebApplication.CreateBuilder(args);

// -----------------------
// Add services to the container
// -----------------------
builder.Services.AddControllersWithViews();

// Use in-memory repository instead of DB
// If you later want DB, re-enable DbContext registration
// builder.Services.AddDbContext<AppDbContext>(options =>
//     options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
// );

builder.Services.AddSingleton<IProductRepository, InMemoryProductRepository>();
// Ensure Orders repo is registered before usage
builder.Services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();
builder.Services.AddSingleton<ISuspendedCartRepository, InMemorySuspendedCartRepository>();

// ⭐ Add Session support
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ⭐ Required for session (IHttpContextAccessor)
builder.Services.AddHttpContextAccessor();

builder.Services.AddHttpContextAccessor();
builder.Services.AddSession();


var app = builder.Build();

// -----------------------
// Configure the HTTP request pipeline
// -----------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// ⭐ Enable Session Middleware
app.UseSession();

// -----------------------
// MVC Route
// -----------------------
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Cart}/{action=Index}/{id?}");

// -----------------------
app.Run();
