using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;
using Pubs.API.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace Pubs.UI.Controllers
{
    public class TitlesController : Controller
    {
        private readonly IHttpClientFactory _httpFactory;
        private const string ClientName = "PubsApi";
        public TitlesController(IHttpClientFactory httpFactory) => _httpFactory = httpFactory;
        private HttpClient CreateClient() => _httpFactory.CreateClient(ClientName);

        public async Task<IActionResult> Index()
        {
            var list = await CreateClient().GetFromJsonAsync<IEnumerable<Title>>("api/titles");
            return View(list ?? new List<Title>());
        }

        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id)) return BadRequest();
            var item = await CreateClient().GetFromJsonAsync<Title>($"api/titles/{Uri.EscapeDataString(id)}");
            if (item == null) return NotFound();
            return View(item);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Title model)
        {
            if (!ModelState.IsValid) return View(model);
            var resp = await CreateClient().PostAsJsonAsync("api/titles", model);
            if (resp.IsSuccessStatusCode) return RedirectToAction(nameof(Index));
            ModelState.AddModelError(string.Empty, $"API error: {resp.StatusCode}");
            return View(model);
        }

        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id)) return BadRequest();
            var item = await CreateClient().GetFromJsonAsync<Title>($"api/titles/{Uri.EscapeDataString(id)}");
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, Title model)
        {
            if (id != model.TitleId) return BadRequest();
            if (!ModelState.IsValid) return View(model);
            var resp = await CreateClient().PutAsJsonAsync($"api/titles/{Uri.EscapeDataString(id)}", model);
            if (resp.IsSuccessStatusCode) return RedirectToAction(nameof(Index));
            ModelState.AddModelError(string.Empty, $"API error: {resp.StatusCode}");
            return View(model);
        }

        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id)) return BadRequest();
            var item = await CreateClient().GetFromJsonAsync<Title>($"api/titles/{Uri.EscapeDataString(id)}");
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var resp = await CreateClient().DeleteAsync($"api/titles/{Uri.EscapeDataString(id)}");
            if (resp.IsSuccessStatusCode) return RedirectToAction(nameof(Index));
            ModelState.AddModelError(string.Empty, $"API error: {resp.StatusCode}");
            return RedirectToAction(nameof(Index));
        }
    }
}
