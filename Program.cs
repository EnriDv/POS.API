using Microsoft.EntityFrameworkCore;
using POS.API.Application.Interfaces;
using POS.API.Application.Services;
using POS.API.Infrastructure.Persistence;
using POS.API.Infrastructure.Repositories;
using Scalar.AspNetCore;
using Shared.Core.Middleware; 

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOpenApi();

builder.Services.AddDbContext<PosDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Admin Services
builder.Services.AddScoped<IPosAdminService, PosAdminService>();
builder.Services.AddScoped<ICommandService, CommandService>();

// POS API Services (for public endpoints)
builder.Services.AddScoped<IPosProductService, PosProductService>();
builder.Services.AddScoped<IPosSettingsService, PosSettingsService>();
builder.Services.AddScoped<IPosAccountService, PosAccountService>();
builder.Services.AddScoped<IPosDashboardService, PosDashboardService>();

// HttpClient for inter-API communication
builder.Services.AddHttpClient();
builder.Services.AddHttpClient("SalesAPI", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ServiceUrls:SalesAPI"] ?? "http://localhost:5002");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});
builder.Services.AddHttpClient("InventoryAPI", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ServiceUrls:InventoryAPI"] ?? "http://localhost:5001");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseMiddleware<ErrorHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("POS API (Kitchen Display) - ISW-312")
               .WithTheme(ScalarTheme.DeepSpace)
               .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });
}


app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
// TODO: Add proper authentication (JWT/OAuth) before production
// app.UseAuthentication();
// app.UseAuthorization();
app.MapControllers();

app.Run();