using GameVault.Api.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using GameVault.Api.Services;
using GameVault.Api.Options;
using GameVault.Api.Services.Rawg;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// EnableRetryOnFailure: retries when the connection drops for a moment (e.g. Azure SQL waking up from pause)
builder.Services.AddDbContext<GameVaultDbContext>(options =>
    options.UseSqlServer(connectionString, sqlOptions => sqlOptions.EnableRetryOnFailure()));

// AddIdentityCore does not register cookie authentication, so the API returns 401 instead of redirecting to a login page
builder.Services
    .AddIdentityCore<ApplicationUser>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<GameVaultDbContext>();


// Validate at startup: the API refuses to start with a missing or invalid configuration
builder.Services
    .AddOptions<JwtOptions>()
    .Bind(builder.Configuration.GetSection(JwtOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

// Optional: without these settings the API still starts, it just creates no admin account
builder.Services
    .AddOptions<AdminSeedOptions>()
    .Bind(builder.Configuration.GetSection(AdminSeedOptions.SectionName));

// Optional: without these settings the API still starts, it just created no demo account
builder.Services
    .AddOptions<DemoSeedOptions>()
    .Bind(builder.Configuration.GetSection(DemoSeedOptions.SectionName));

// Rawg settings: BaseUrl and CacheDays from appsettings.json, ApiKey from user-secrets
builder.Services
    .AddOptions<RawgOptions>()
    .Bind(builder.Configuration.GetSection(RawgOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

// The JWT bearer handler is configured before the app is built, so it reads the same section directly
var jwtOptions =
    builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
    ?? throw new InvalidOperationException("JWT configuration not found");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwtOptions.Issuer,
            ValidAudience = jwtOptions.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Convert.FromBase64String(jwtOptions.Key))
        };
    });


builder.Services.AddScoped<TokenService>();

builder.Services.AddScoped<AdminSeeder>();

builder.Services.AddScoped<DemoSeeder>();

// Types HttpClient: the factory created RawgServices with an HttpClient alreay configured for RAWG
builder.Services.AddHttpClient<IRawgService, RawgService>((serviceProvider, client) =>
{
    var rawgOptions = serviceProvider.GetRequiredService<IOptions<RawgOptions>>().Value;
    client.BaseAddress = new Uri(rawgOptions.BaseUrl);

    client.Timeout = TimeSpan.FromSeconds(10);
});

// Scoped like the DbContext it uses: one instance per HTTP request
builder.Services.AddScoped<GameService>();

builder.Services.AddScoped<LibraryService>();

builder.Services.AddScoped<WishlistService>();

builder.Services.AddControllers();

// Every error responses uses the same ProblemDetails JSON format
builder.Services.AddProblemDetails();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Prepares the database at startup: applies the missing migrations, then creates the Admin role and the first admin account.
// The DbContext and AdminSeeder are scoped services and there is no request yet, so we create a scope by hand
using (var scope = app.Services.CreateScope())
{
    // Creates the database if it does not exist yet. Must run before the seeders, which need the tables
    var db = scope.ServiceProvider.GetRequiredService<GameVaultDbContext>();
    await db.Database.MigrateAsync();

    var seeder = scope.ServiceProvider.GetRequiredService<AdminSeeder>();
    await seeder.SeedAsync();

    var demoSeeder = scope.ServiceProvider.GetRequiredService<DemoSeeder>();
    await demoSeeder.SeedAsync();
}

// In production, unhandled exceptions become a generic 500 ProblemDetails without internal details
// (in development the developer exception page keeps showing the details)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler();
}

// Empty error responses (e.g. the 401 from the JWT middleware, unknown routes) get a ProblemDetails body
app.UseStatusCodePages();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// HTTPS redirection breaks emulator calls over plain HTTP during development
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
