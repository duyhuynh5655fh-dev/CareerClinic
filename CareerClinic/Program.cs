using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

using CareerClinic.Components;
using CareerClinic.Models;
using CareerClinic.Data;
using CareerClinic.Services;

var builder = WebApplication.CreateBuilder(args);

// Blazor Configuration
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// InvalidOperationException für <AuthorizeView> & [Authorize]
builder.Services.AddCascadingAuthenticationState();

// PostgreSQL Database
builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// ASP.NET Core Identity 
builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// Controllers
builder.Services.AddControllers();

// Register Application Services
builder.Services.AddScoped<ProfileService>();
builder.Services.AddScoped<UserStateService>();
builder.Services.AddScoped<PortfolioService>();

// Cookies 
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/login";
    options.LogoutPath = "/logout";
    options.AccessDeniedPath = "/access-denied";
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

// Build Application
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

// Authentication & Authorization (MUSS vor MapControllers & MapRazorComponents stehen)
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapControllers();

app.MapPost("/logout", async (SignInManager<ApplicationUser> signInManager) =>
{
    await signInManager.SignOutAsync();
    return Results.Redirect("/login");
});

app.MapStaticAssets();

// Razor Components
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();