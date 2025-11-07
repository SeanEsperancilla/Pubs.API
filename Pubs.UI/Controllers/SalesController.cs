using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;
using Pubs.API.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace Pubs.UI.Controllers
{
    public class SalesController : Controller
    {
        private readonly IHttpClientFactory _httpFactory;
        private const string ClientName = "PubsApi";
        public SalesController(IHttpClientFactory httpFactory) => _httpFactory = httpFactory;
        private HttpClient CreateClient() => _httpFactory.CreateClient(ClientName);

        public async Task<IActionResult> Index()
        {
            var list = await CreateClient().GetFromJsonAsync<IEnumerable<Sale>>("api/sales");
            return View(list ?? new List<Sale>());
        }

        public async Task<IActionResult> Details(string storId, string ordNum, string titleId)
        {
            if (string.IsNullOrEmpty(storId) || string.IsNullOrEmpty(ordNum) || string.IsNullOrEmpty(titleId)) return BadRequest();
            var item = await CreateClient().GetFromJsonAsync<Sale>($"api/sales/{Uri.EscapeDataString(storId)}/{Uri.EscapeDataString(ordNum)}/{Uri.EscapeDataString(titleId)}");
            if (item == null) return NotFound();
            return View(item);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Sale model)
        {
            if (!ModelState.IsValid) return View(model);
            var resp = await CreateClient().PostAsJsonAsync("api/sales", model);
            if (resp.IsSuccessStatusCode) return RedirectToAction(nameof(Index));
            ModelState.AddModelError(string.Empty, $"API error: {resp.StatusCode}");
            return View(model);
        }

        public async Task<IActionResult> Edit(string storId, string ordNum, string titleId)
        {
            if (string.IsNullOrEmpty(storId) || string.IsNullOrEmpty(ordNum) || string.IsNullOrEmpty(titleId)) return BadRequest();
            var item = await CreateClient().GetFromJsonAsync<Sale>($"api/sales/{Uri.EscapeDataString(storId)}/{Uri.EscapeDataString(ordNum)}/{Uri.EscapeDataString(titleId)}");
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string storId, string ordNum, string titleId, Sale model)
        {
            if (storId != model.StorId || ordNum != model.OrdNum || titleId != model.TitleId) return BadRequest();
            if (!ModelState.IsValid) return View(model);
            var resp = await CreateClient().PutAsJsonAsync($"api/sales/{Uri.EscapeDataString(storId)}/{Uri.EscapeDataString(ordNum)}/{Uri.EscapeDataString(titleId)}", model);
            if (resp.IsSuccessStatusCode) return RedirectToAction(nameof(Index));
            ModelState.AddModelError(string.Empty, $"API error: {resp.StatusCode}");
            return View(model);
        }

        public async Task<IActionResult> Delete(string storId, string ordNum, string titleId)
        {
            if (string.IsNullOrEmpty(storId) || string.IsNullOrEmpty(ordNum) || string.IsNullOrEmpty(titleId)) return BadRequest();
            var item = await CreateClient().GetFromJsonAsync<Sale>($"api/sales/{Uri.EscapeDataString(storId)}/{Uri.EscapeDataString(ordNum)}/{Uri.EscapeDataString(titleId)}");
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string storId, string ordNum, string titleId)
        {
            var resp = await CreateClient().DeleteAsync($"api/sales/{Uri.EscapeDataString(storId)}/{Uri.EscapeDataString(ordNum)}/{Uri.EscapeDataString(titleId)}");
            if (resp.IsSuccessStatusCode) return RedirectToAction(nameof(Index));
            ModelState.AddModelError(string.Empty, $"API error: {resp.StatusCode}");
            return RedirectToAction(nameof(Index));
        }
    }
}
