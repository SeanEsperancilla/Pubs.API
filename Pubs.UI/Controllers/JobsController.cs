using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;
using Pubs.API.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace Pubs.UI.Controllers
{
    public class JobsController : Controller
    {
        private readonly IHttpClientFactory _httpFactory;
        private const string ClientName = "PubsApi";
        public JobsController(IHttpClientFactory httpFactory) => _httpFactory = httpFactory;
        private HttpClient CreateClient() => _httpFactory.CreateClient(ClientName);

        public async Task<IActionResult> Index()
        {
            var list = await CreateClient().GetFromJsonAsync<IEnumerable<Job>>("api/jobs");
            return View(list ?? new List<Job>());
        }

        public async Task<IActionResult> Details(short id)
        {
            var item = await CreateClient().GetFromJsonAsync<Job>($"api/jobs/{id}");
            if (item == null) return NotFound();
            return View(item);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Job model)
        {
            if (!ModelState.IsValid) return View(model);
            var resp = await CreateClient().PostAsJsonAsync("api/jobs", model);
            if (resp.IsSuccessStatusCode) return RedirectToAction(nameof(Index));
            ModelState.AddModelError(string.Empty, $"API error: {resp.StatusCode}");
            return View(model);
        }

        public async Task<IActionResult> Edit(short id)
        {
            var item = await CreateClient().GetFromJsonAsync<Job>($"api/jobs/{id}");
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(short id, Job model)
        {
            if (id != model.JobId) return BadRequest();
            if (!ModelState.IsValid) return View(model);
            var resp = await CreateClient().PutAsJsonAsync($"api/jobs/{id}", model);
            if (resp.IsSuccessStatusCode) return RedirectToAction(nameof(Index));
            ModelState.AddModelError(string.Empty, $"API error: {resp.StatusCode}");
            return View(model);
        }

        public async Task<IActionResult> Delete(short id)
        {
            var item = await CreateClient().GetFromJsonAsync<Job>($"api/jobs/{id}");
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(short id)
        {
            var resp = await CreateClient().DeleteAsync($"api/jobs/{id}");
            if (resp.IsSuccessStatusCode) return RedirectToAction(nameof(Index));
            ModelState.AddModelError(string.Empty, $"API error: {resp.StatusCode}");
            return RedirectToAction(nameof(Index));
        }
    }
}
