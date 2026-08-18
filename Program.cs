using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SecureVault.Authorization.Handlers;
using SecureVault.Authorization.Requirements;
using SecureVault.Data;
using SecureVault.Models;

var builder = WebApplication.CreateBuilder(args);

// 1️⃣ MVC add karo
builder.Services.AddControllersWithViews();

// 2️⃣ In-Memory Database add karo
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("SecureVaultDb"));

// 3️⃣ Identity add karo — YAHAN MAGIC HOTI HAI
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// 4️⃣ Policy-based Authorization
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ITDepartmentOnly", policy =>
        policy.Requirements.Add(new DepartmentRequirement("IT")));

    options.AddPolicy("EstablishedEmployee", policy =>
        policy.Requirements.Add(new MinimumAccountAgeRequirement(0)));

    options.AddPolicy("SeniorManager", policy =>
    {
        policy.RequireRole("Manager", "Admin");
        policy.Requirements.Add(new MinimumAccountAgeRequirement(0));
    });
});

// 5️⃣ Handlers DI mein register karo
builder.Services.AddScoped<IAuthorizationHandler, DepartmentHandler>();
builder.Services.AddScoped<IAuthorizationHandler, MinimumAccountAgeHandler>();

// 6️⃣ Cookie settings
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
});

var app = builder.Build();

// 7️⃣ Error handling — YE NAYA HAI ✨
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// 403, 404 handle karo — Development mein bhi kaam karega
app.UseStatusCodePagesWithReExecute("/Home/StatusCode", "?code={0}");

// Seed Data
await SeedData(app);

// Middleware pipeline — ORDER MATTER KARTA HAI!
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication(); // "Kaun hai tu?"
app.UseAuthorization();  // "Tujhe permission hai?"

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

// ─── Seed Data Function ───────────────────────────────
async Task SeedData(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

    string[] roles = ["Admin", "Manager", "Employee", "Guest"];
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }

    if (await userManager.FindByEmailAsync("admin@securevault.com") == null)
    {
        var admin = new AppUser
        {
            UserName = "admin@securevault.com",
            Email = "admin@securevault.com",
            FullName = "System Administrator",
            Department = "IT",
            EmailConfirmed = true
        };
        await userManager.CreateAsync(admin, "Admin123!");
        await userManager.AddToRoleAsync(admin, "Admin");
    }
}