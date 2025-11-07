using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;
using Pubs.API.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace Pubs.UI.Controllers
{
    public class DiscountsController : Controller
    {
        private readonly IHttpClientFactory _httpFactory;
        private const string ClientName = "PubsApi";
        public DiscountsController(IHttpClientFactory httpFactory) => _httpFactory = httpFactory;
        private HttpClient CreateClient() => _httpFactory.CreateClient(ClientName);

        public async Task<IActionResult> Index()
        {
            var list = await CreateClient().GetFromJsonAsync<IEnumerable<Discount>>("api/discounts");
            return View(list ?? new List<Discount>());
        }

        public async Task<IActionResult> Details(string discountType, string storId)
        {
            if (string.IsNullOrEmpty(discountType) || string.IsNullOrEmpty(storId)) return BadRequest();
            var item = await CreateClient().GetFromJsonAsync<Discount>($"api/discounts/{Uri.EscapeDataString(discountType)}/{Uri.EscapeDataString(storId)}");
            if (item == null) return NotFound();
            return View(item);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Discount model)
        {
            if (!ModelState.IsValid) return View(model);
            var resp = await CreateClient().PostAsJsonAsync("api/discounts", model);
            if (resp.IsSuccessStatusCode) return RedirectToAction(nameof(Index));
            ModelState.AddModelError(string.Empty, $"API error: {resp.StatusCode}");
            return View(model);
        }

        public async Task<IActionResult> Edit(string discountType, string storId)
        {
            if (string.IsNullOrEmpty(discountType) || string.IsNullOrEmpty(storId)) return BadRequest();
            var item = await CreateClient().GetFromJsonAsync<Discount>($"api/discounts/{Uri.EscapeDataString(discountType)}/{Uri.EscapeDataString(storId)}");
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string discountType, string storId, Discount model)
        {
            if (discountType != model.Discounttype || storId != model.StorId) return BadRequest();
            if (!ModelState.IsValid) return View(model);
            var resp = await CreateClient().PutAsJsonAsync($"api/discounts/{Uri.EscapeDataString(discountType)}/{Uri.EscapeDataString(storId)}", model);
            if (resp.IsSuccessStatusCode) return RedirectToAction(nameof(Index));
            ModelState.AddModelError(string.Empty, $"API error: {resp.StatusCode}");
            return View(model);
        }

        public async Task<IActionResult> Delete(string discountType, string storId)
        {
            if (string.IsNullOrEmpty(discountType) || string.IsNullOrEmpty(storId)) return BadRequest();
            var item = await CreateClient().GetFromJsonAsync<Discount>($"api/discounts/{Uri.EscapeDataString(discountType)}/{Uri.EscapeDataString(storId)}");
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string discountType, string storId)
        {
            var resp = await CreateClient().DeleteAsync($"api/discounts/{Uri.EscapeDataString(discountType)}/{Uri.EscapeDataString(storId)}");
            if (resp.IsSuccessStatusCode) return RedirectToAction(nameof(Index));
            ModelState.AddModelError(string.Empty, $"API error: {resp.StatusCode}");
            return RedirectToAction(nameof(Index));
        }
    }
}
