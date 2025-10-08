using CarRentalApi.Data;
using Microsoft.EntityFrameworkCore;
using CarRentalApi.Services;
using CarRentalApi.Middlewares;
using CarRentalApi.Configurations;

var builder = WebApplication.CreateBuilder(args);

// Add configuration section for pricing
builder.Services.Configure<RentalPricingOptions>(builder.Configuration.GetSection("RentalPricing"));

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Use InMemory Db for this exercise
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("CarRentalDb"));

// DI for repository and service
builder.Services.AddScoped<IRentalRepository, RentalRepository>();
builder.Services.AddScoped<IPriceCalculatorFactory, PriceCalculatorFactory>();
builder.Services.AddScoped<IRentalService, RentalService>();

var app = builder.Build();
// Global exception handling middleware

app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
