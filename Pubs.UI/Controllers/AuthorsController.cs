using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;
using Pubs.API.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace Pubs.UI.Controllers
{
    public class AuthorsController : Controller
    {
        private readonly IHttpClientFactory _httpFactory;
        private const string ClientName = "PubsApi";

        public AuthorsController(IHttpClientFactory httpFactory)
        {
            _httpFactory = httpFactory;
        }

        private HttpClient CreateClient() => _httpFactory.CreateClient(ClientName);

        // GET: /Authors
        public async Task<IActionResult> Index()
        {
            var client = CreateClient();
            var authors = await client.GetFromJsonAsync<IEnumerable<Author>>("api/authors");
            return View(authors ?? new List<Author>());
        }

        // GET: /Authors/Details/{id}
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id)) return BadRequest();
            var client = CreateClient();
            var author = await client.GetFromJsonAsync<Author>($"api/authors/{Uri.EscapeDataString(id)}");
            if (author == null) return NotFound();
            return View(author);
        }

        // GET: /Authors/Create
        public IActionResult Create() => View();

        // POST: /Authors/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Author model)
        {
            if (!ModelState.IsValid) return View(model);
            var client = CreateClient();
            var response = await client.PostAsJsonAsync("api/authors", model);
            if (response.IsSuccessStatusCode) return RedirectToAction(nameof(Index));
            ModelState.AddModelError(string.Empty, $"API error: {response.StatusCode}");
            return View(model);
        }

        // GET: /Authors/Edit/{id}
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id)) return BadRequest();
            var client = CreateClient();
            var author = await client.GetFromJsonAsync<Author>($"api/authors/{Uri.EscapeDataString(id)}");
            if (author == null) return NotFound();
            return View(author);
        }

        // POST: /Authors/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, Author model)
        {
            if (id != model.AuId) return BadRequest();
            if (!ModelState.IsValid) return View(model);

            var client = CreateClient();
            var response = await client.PutAsJsonAsync($"api/authors/{Uri.EscapeDataString(id)}", model);
            if (response.IsSuccessStatusCode) return RedirectToAction(nameof(Index));
            ModelState.AddModelError(string.Empty, $"API error: {response.StatusCode}");
            return View(model);
        }

        // GET: /Authors/Delete/{id}
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id)) return BadRequest();
            var client = CreateClient();
            var author = await client.GetFromJsonAsync<Author>($"api/authors/{Uri.EscapeDataString(id)}");
            if (author == null) return NotFound();
            return View(author);
        }

        // POST: /Authors/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var client = CreateClient();
            var response = await client.DeleteAsync($"api/authors/{Uri.EscapeDataString(id)}");
            if (response.IsSuccessStatusCode) return RedirectToAction(nameof(Index));
            ModelState.AddModelError(string.Empty, $"API error: {response.StatusCode}");
            return RedirectToAction(nameof(Index));
        }
    }
}
