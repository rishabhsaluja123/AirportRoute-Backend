using AirportRoute.Application.Abstraction.IServices;
using AirportRoute.Infrastructure.Services;
using Microsoft.Extensions.Caching.Memory;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Information);

builder.Services.AddControllers();

builder.Services.AddHttpClient<IAirportApiClient, AirportApiClient>((sp, http) =>
{
    var cfg = sp.GetRequiredService<IConfiguration>().GetSection("AirportApi");

    http.BaseAddress = new Uri(cfg["BaseUrl"]!);

    http.DefaultRequestHeaders.Add(
        "Tenant-Identifier",
        cfg["TenantIdentifier"]!
    );
});

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(
        builder =>
        {
            builder.AllowAnyOrigin() 
                   .AllowAnyHeader()
                   .AllowAnyMethod();
        });
});

builder.Services.AddOpenApi();               
builder.Services.AddEndpointsApiExplorer();  
builder.Services.AddSwaggerGen();            


builder.Services.AddScoped<IAirportService, AirportService>();


builder.Services.AddMemoryCache();
builder.Services.AddScoped<IAirportCacheService, AirportCacheService>();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
