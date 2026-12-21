using SalesAPI.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using SalesAPI.Models;
using SalesAPI.Filters;
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Adding the identity services to the application
builder.Services.AddIdentityApiEndpoints<ApplicationUser>()   //Identity services for api authenticaiton
.AddRoles<IdentityRole>()                                       // Add support for application roles
.AddEntityFrameworkStores<AppDbContext>();                      // Connects identity's user and role storage to EF core database.

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "SalesManagement.Auth";            // Cookie name
    options.Cookie.HttpOnly = true;                          // Protects cookie from being read with js.
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.None;             // This allows us to have cross site cookies.
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularPolicy",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200",
            "http://localhost:5173",
                    "https://frontendsalesmanagement.miguelcastrejongal.workers.dev")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });
});

builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-XSRF-TOKEN";

    options.Cookie.Name = "SalesManagement.Antiforgery";

    options.Cookie.HttpOnly = true;

    options.Cookie.SecurePolicy =
        CookieSecurePolicy.Always;

    options.Cookie.SameSite =
        SameSiteMode.None;
});

builder.Services.AddScoped<ValidateAntiforgeryTokenFilter>(); // Adds the filter for antiforgery token validation.

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedProto;

    options.KnownProxies.Clear();
    options.KnownIPNetworks.Clear();

    options.ForwardLimit = 1;
});


builder.Logging.AddFilter(
    "Microsoft.AspNetCore.HttpOverrides",
    LogLevel.Debug);

var app = builder.Build();

app.UseForwardedHeaders();

// Comment this out when there are pending migrations to be done
// // Apply pending migrations
// using (var scope = app.Services.CreateScope())
// {
//     var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
//     await db.Database.MigrateAsync();
// }

// This will run the identity seeder which creates the demo users and assigns them a role in case they dont exist.
// In railway we use variables for DemoUsers__AdminEmail, AdminPassword, SalesRepEmail, and SalesRepPassword.
using (var scope = app.Services.CreateScope())
{
    await IdentitySeeder.SeedAsync(
        scope.ServiceProvider,
        app.Configuration);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("AngularPolicy");

// Authentication needs to run before authorization.
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Adds identity's built in authentication endpoints under /auth
app.MapGroup("/auth")
   .MapIdentityApi<ApplicationUser>();

app.MapGet("/debug/scheme", (HttpContext context) =>
    Results.Ok(new
    {
        context.Request.Scheme,
        context.Request.IsHttps
    }));

app.Run();
