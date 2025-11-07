using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;
using Pubs.API.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace Pubs.UI.Controllers
{
    public class RoyschedsController : Controller
    {
        private readonly IHttpClientFactory _httpFactory;
        private const string ClientName = "PubsApi";
        public RoyschedsController(IHttpClientFactory httpFactory) => _httpFactory = httpFactory;
        private HttpClient CreateClient() => _httpFactory.CreateClient(ClientName);

        public async Task<IActionResult> Index()
        {
            var list = await CreateClient().GetFromJsonAsync<IEnumerable<Roysched>>("api/roysched");
            return View(list ?? new List<Roysched>());
        }

        public async Task<IActionResult> Details(string titleId)
        {
            if (string.IsNullOrEmpty(titleId)) return BadRequest();
            var item = await CreateClient().GetFromJsonAsync<Roysched>($"api/roysched/{Uri.EscapeDataString(titleId)}");
            if (item == null) return NotFound();
            return View(item);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Roysched model)
        {
            if (!ModelState.IsValid) return View(model);
            var resp = await CreateClient().PostAsJsonAsync("api/roysched", model);
            if (resp.IsSuccessStatusCode) return RedirectToAction(nameof(Index));
            ModelState.AddModelError(string.Empty, $"API error: {resp.StatusCode}");
            return View(model);
        }

        public async Task<IActionResult> Edit(string titleId)
        {
            if (string.IsNullOrEmpty(titleId)) return BadRequest();
            var item = await CreateClient().GetFromJsonAsync<Roysched>($"api/roysched/{Uri.EscapeDataString(titleId)}");
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string titleId, Roysched model)
        {
            if (titleId != model.TitleId) return BadRequest();
            if (!ModelState.IsValid) return View(model);
            var resp = await CreateClient().PutAsJsonAsync($"api/roysched/{Uri.EscapeDataString(titleId)}", model);
            if (resp.IsSuccessStatusCode) return RedirectToAction(nameof(Index));
            ModelState.AddModelError(string.Empty, $"API error: {resp.StatusCode}");
            return View(model);
        }

        public async Task<IActionResult> Delete(string titleId)
        {
            if (string.IsNullOrEmpty(titleId)) return BadRequest();
            var item = await CreateClient().GetFromJsonAsync<Roysched>($"api/roysched/{Uri.EscapeDataString(titleId)}");
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string titleId)
        {
            var resp = await CreateClient().DeleteAsync($"api/roysched/{Uri.EscapeDataString(titleId)}");
            if (resp.IsSuccessStatusCode) return RedirectToAction(nameof(Index));
            ModelState.AddModelError(string.Empty, $"API error: {resp.StatusCode}");
            return RedirectToAction(nameof(Index));
        }
    }
}
