// Daniel Endara Guarderas
// Prameswara Wardhana

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SurveySays.Data;
using Microsoft.AspNetCore.HttpOverrides;
using SurveySays.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// NEW (A9): Register API discovery and Swagger documentation.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// NEW: Razor Pages — required because the scaffolded Identity UI (Login,
// Register, etc.) is built with Razor Pages, even though the rest of this
// app is MVC.
builder.Services.AddRazorPages();

// NEW: EF Core + PostgreSQL, reading the connection string from User Secrets
// (dev) or appsettings.Production.json (prod) — both already configured.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// NEW: Identity itself, with the simplified classroom password policy.
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.Password.RequiredLength = 8;
    options.Password.RequiredUniqueChars = 1;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
})
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

// NEW: Google authentication. The Client ID and Client Secret are read
// from configuration instead of being written directly into the code.
// In development, these values will come from User Secrets.
builder.Services.AddAuthentication()
    .AddGoogle(options =>
    {
        options.ClientId =
            builder.Configuration["Authentication:Google:ClientId"]
            ?? throw new InvalidOperationException(
                "The Google client ID is not configured.");

        options.ClientSecret =
            builder.Configuration["Authentication:Google:ClientSecret"]
            ?? throw new InvalidOperationException(
                "The Google client secret is not configured.");
    });

// NEW: trust the forwarded request information sent by the Codespaces
// proxy and by Nginx in production. This allows ASP.NET Core to use the
// original host and scheme instead of generating redirects to localhost.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor |
        ForwardedHeaders.XForwardedProto |
        ForwardedHeaders.XForwardedHost;

    // NEW: Codespaces and our production reverse proxy are outside the
    // default trusted proxy list, so allow forwarded headers from them.
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

// NEW (A7): Groq settings (ApiKey, Model, ...) come from the "Groq" section of
// User Secrets in development and appsettings.Production.json on the server.
builder.Services.Configure<GroqOptions>(
    builder.Configuration.GetSection(GroqOptions.SectionName));

// NEW (A7): a typed HttpClient. The factory manages the connections, and the
// service receives its own HttpClient through constructor injection.
builder.Services.AddHttpClient<IAiCategorizationService, GroqCategorizationService>();

// NEW (A7): in-memory cache that holds AI proposals until an admin approves.
builder.Services.AddMemoryCache();

// NEW (A8): Ordering Game rules (top-five ranking, validation, scoring).
builder.Services.AddScoped<OrderingGameService>();
// NEW (A10): Survey Feud rules (uses OrderingGameService for the ranking).
builder.Services.AddScoped<FeudService>();

var app = builder.Build();

// NEW: apply the forwarded host, protocol, and client information before
// redirects or authorization middleware use the request information.
app.UseForwardedHeaders();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");

    // The default HSTS value is 30 days. You may want to change this for
    // production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// NEW: Authentication must run BEFORE Authorization — authentication figures
// out WHO the user is; authorization then checks WHAT that user can do.
app.UseAuthentication();
app.UseAuthorization();

// NEW (A9): Enable Swagger only in the development environment.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// NEW: required so the scaffolded Identity Razor Pages (under Areas/Identity)
// are actually reachable.
app.MapRazorPages();

// NEW: seed roles and users before the app starts serving requests. Safe to
// run on every startup — it only fills in what's missing.
using (var scope = app.Services.CreateScope())
{
    await DbInitializerAndSeeder.SeedAsync(scope.ServiceProvider);
}

app.Run();