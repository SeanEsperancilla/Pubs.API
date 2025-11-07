using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;
using Pubs.API.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace Pubs.UI.Controllers
{
    public class TitleauthorsController : Controller
    {
        private readonly IHttpClientFactory _httpFactory;
        private const string ClientName = "PubsApi";
        public TitleauthorsController(IHttpClientFactory httpFactory) => _httpFactory = httpFactory;
        private HttpClient CreateClient() => _httpFactory.CreateClient(ClientName);

        public async Task<IActionResult> Index()
        {
            var list = await CreateClient().GetFromJsonAsync<IEnumerable<Titleauthor>>("api/titleauthor");
            return View(list ?? new List<Titleauthor>());
        }

        public async Task<IActionResult> Details(string auId, string titleId)
        {
            if (string.IsNullOrEmpty(auId) || string.IsNullOrEmpty(titleId)) return BadRequest();
            var item = await CreateClient().GetFromJsonAsync<Titleauthor>($"api/titleauthor/{Uri.EscapeDataString(auId)}/{Uri.EscapeDataString(titleId)}");
            if (item == null) return NotFound();
            return View(item);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Titleauthor model)
        {
            if (!ModelState.IsValid) return View(model);
            var resp = await CreateClient().PostAsJsonAsync("api/titleauthor", model);
            if (resp.IsSuccessStatusCode) return RedirectToAction(nameof(Index));
            ModelState.AddModelError(string.Empty, $"API error: {resp.StatusCode}");
            return View(model);
        }

        public async Task<IActionResult> Edit(string auId, string titleId)
        {
            if (string.IsNullOrEmpty(auId) || string.IsNullOrEmpty(titleId)) return BadRequest();
            var item = await CreateClient().GetFromJsonAsync<Titleauthor>($"api/titleauthor/{Uri.EscapeDataString(auId)}/{Uri.EscapeDataString(titleId)}");
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string auId, string titleId, Titleauthor model)
        {
            if (auId != model.AuId || titleId != model.TitleId) return BadRequest();
            if (!ModelState.IsValid) return View(model);
            var resp = await CreateClient().PutAsJsonAsync($"api/titleauthor/{Uri.EscapeDataString(auId)}/{Uri.EscapeDataString(titleId)}", model);
            if (resp.IsSuccessStatusCode) return RedirectToAction(nameof(Index));
            ModelState.AddModelError(string.Empty, $"API error: {resp.StatusCode}");
            return View(model);
        }

        public async Task<IActionResult> Delete(string auId, string titleId)
        {
            if (string.IsNullOrEmpty(auId) || string.IsNullOrEmpty(titleId)) return BadRequest();
            var item = await CreateClient().GetFromJsonAsync<Titleauthor>($"api/titleauthor/{Uri.EscapeDataString(auId)}/{Uri.EscapeDataString(titleId)}");
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string auId, string titleId)
        {
            var resp = await CreateClient().DeleteAsync($"api/titleauthor/{Uri.EscapeDataString(auId)}/{Uri.EscapeDataString(titleId)}");
            if (resp.IsSuccessStatusCode) return RedirectToAction(nameof(Index));
            ModelState.AddModelError(string.Empty, $"API error: {resp.StatusCode}");
            return RedirectToAction(nameof(Index));
        }
    }
}
