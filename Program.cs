using Microsoft.EntityFrameworkCore;
using LibrarySystem.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<MyDBContext>(options =>
{
    options.UseSqlServer("Data Source=.;" +
                         "Initial Catalog=LibrarySystem;" +
                         "TrustServerCertificate=True;" +
                         "Integrated Security=True;" +
                         "Trusted_Connection=True;");
});

// Add session services
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Session timeout
    options.Cookie.HttpOnly = true; // Ensures the cookie is accessible only by the server
    options.Cookie.IsEssential = true; // Required for GDPR compliance
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest; // Adjusted to match security level
});

builder.Services.AddAuthentication("LibraryCookieAuth")
    .AddCookie("LibraryCookieAuth", options =>
    {
        options.LoginPath = "/Admin/Login"; // مسیر ورود
        options.AccessDeniedPath = "/Home/AccessDenied"; // مسیر عدم دسترسی
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminMain", policy => policy.RequireRole("AdminMain"));
    options.AddPolicy("Admin", policy => policy.RequireRole("Admin", "AdminMain"));
    options.AddPolicy("User", policy => policy.RequireRole("User", "Admin", "AdminMain"));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts(); // Enforces HTTP Strict Transport Security
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Enable session middleware
app.UseSession();

app.UseAuthentication(); // Ensure authentication for secured routes
app.UseAuthorization(); // Enable authorization middleware

// Map default controller routes
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Add custom endpoints
app.MapControllerRoute(
    name: "admin",
    pattern: "{controller=Admin}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "reservation",
    pattern: "{controller=Reservation}/{action=ReserveBook}/{id?}");

app.MapControllerRoute(
    name: "borrow",
    pattern: "{controller=Reservation}/{action=BorrowList}/{id?}"); // گزارش امانت‌ها

app.Run();
