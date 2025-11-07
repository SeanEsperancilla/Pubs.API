using Microsoft.EntityFrameworkCore;
using Pubs.API.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Register PubsContext with connection string from configuration.
// Ensure "DefaultConnection" exists in appsettings.json
builder.Services.AddDbContext<PubsContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Allow CORS for local UI during development. Adjust origins for production.
builder.Services.AddCors(options =>
{
    options.AddPolicy("LocalDevCors", policy =>
    {
        policy.AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials()
              .SetIsOriginAllowed(origin =>
                  // allow localhost origins; change or restrict as needed
                  origin.StartsWith("http://localhost:5258") || origin.StartsWith("https://localhost:5258"));
    });
}); 

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Enable CORS before routing/controllers
app.UseCors("LocalDevCors");

app.UseHttpsRedirection();

// Authentication (if you add auth later) should go before Authorization
// app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
