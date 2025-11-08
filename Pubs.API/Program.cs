using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Pubs.API.Identity;
using Pubs.API.Models;
using Pubs.API.Filters;
using Pubs.API.Mapping;
using AutoMapper;
using Microsoft.OpenApi.Models;
using Microsoft.Extensions.Logging;
using System.IdentityModel.Tokens.Jwt;

var builder = WebApplication.CreateBuilder(args);

// Connection string used for both PubsContext and ApplicationDbContext
var conn = builder.Configuration.GetConnectionString("DefaultConnection");

// Add DbContexts
builder.Services.AddDbContext<PubsContext>(options =>
    options.UseSqlServer(conn));

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(conn));

// Identity
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// NOTE: JWT setup is intentionally left commented out — authorization is disabled below.
// If you later want JWT auth, uncomment and configure the block using your Jwt:Key.
// var jwtCfg = builder.Configuration.GetSection("Jwt");
// var keyBytes = Encoding.UTF8.GetBytes(jwtCfg["Key"] ?? throw new InvalidOperationException("Jwt:Key not set"));
// var signingKey = new SymmetricSecurityKey(keyBytes);

// AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// Filters and Controllers
builder.Services.AddControllers(options =>
{
    options.Filters.Add<ApiExceptionFilter>();
    options.Filters.Add<ApiActionFilter>();
    options.Filters.Add<ValidateModelFilter>();
});

// CORS for local UI during development. Adjust origins for production.
builder.Services.AddCors(options =>
{
    options.AddPolicy("LocalDevCors", policy =>
    {
        policy.AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials()
              .SetIsOriginAllowed(origin =>
                  origin.StartsWith("http://localhost:5258") || origin.StartsWith("https://localhost:5258"));
    });
});

// Swagger / OpenAPI with Bearer (apiKey) input
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Pubs.API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter: Bearer {your token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" },
                Scheme = "oauth2",
                Name = "Bearer",
                In = ParameterLocation.Header
            },
            new List<string>()
        }
    });
});

// IMPORTANT: Authorization globally disabled.
// Remove any global FallbackPolicy or AuthorizeFilter so endpoints are public by default.
// Do not register a global FallbackPolicy here.
// If you need per-endpoint protection later, add [Authorize] to controllers/actions or re-enable policies.

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Routing
app.UseRouting();

// Enable CORS before other middleware
app.UseCors("LocalDevCors");

app.UseHttpsRedirection();

// Authorization and Authentication middleware intentionally omitted to disable authorization
// If you later re-enable auth, restore these calls:
// app.UseAuthentication();
// app.UseAuthorization();

app.MapControllers();

app.Run();

