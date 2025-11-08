using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Pubs.UI.Services;
using System;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// HttpContext accessor (used by ApiTokenHandler to read tokens from the current user/session)
builder.Services.AddHttpContextAccessor();

// Register the delegating handler that adds the API token to outgoing requests
builder.Services.AddTransient<ApiTokenHandler>();

// Use configuration for API base address (fallback to hardcoded if not provided)
var apiBase = builder.Configuration["PubsApi:BaseUrl"] ?? "http://localhost:5258/";

// Register named HttpClient that targets the API and uses ApiTokenHandler
builder.Services.AddHttpClient("PubsApi", client =>
{
    client.BaseAddress = new Uri(apiBase);
    client.DefaultRequestHeaders.Accept.Add(
        new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
})
.AddHttpMessageHandler<ApiTokenHandler>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// NOTE: Remove UseAuthorization unless you register authentication or depend on [Authorize] attributes.
// If you later add authentication, re-enable authentication middleware here.
// app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();