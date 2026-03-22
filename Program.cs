using CrudBlazorServer10.Data;
using Microsoft.EntityFrameworkCore;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Serilog for hosting logs
    builder.Host.UseSerilog();

    // PostgreSQL connection string (prefer appsettings.json)
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                           ?? "Host=localhost;Database=CrudBlazorDb;Username=postgres;Password=yourpassword;Port=5432";

    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(connectionString));

    builder.Services.AddRazorPages();
    builder.Services.AddServerSideBlazor();

    // Optional: register a service layer in future
    // builder.Services.AddScoped<IProductService, ProductService>();

    var app = builder.Build();

    // Centralized exception handling for non-development environments
    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Error");
        app.UseHsts();
    }
    else
    {
        app.UseDeveloperExceptionPage();
    }

    app.UseStaticFiles();
    app.UseRouting();

    app.MapBlazorHub();
    app.MapFallbackToPage("/_Host");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Unhandled exception during startup");
}
finally
{
    Log.CloseAndFlush();
}
