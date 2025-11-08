using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using Pubs.UI.Models;
using System;

namespace Pubs.UI.Controllers
{
    public class AuthorsController : Controller
    {
        private readonly IHttpClientFactory _httpFactory;
        private const string ClientName = "PubsApi";
        private const string TokenCookieName = "PubsApiToken";

        public AuthorsController(IHttpClientFactory httpFactory) => _httpFactory = httpFactory;

        private HttpClient CreateClient()
        {
            var client = _httpFactory.CreateClient(ClientName);
            // base address should be configured in Program.cs when registering the named client
            return client;
        }

        // GET: /Authors
        public async Task<IActionResult> Index()
        {
            var client = CreateClient();
            var items = await client.GetFromJsonAsync<IEnumerable<AuthorViewModel>>("api/authors");
            return View(items);
        }

        // GET: /Authors/Details/{id}
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return BadRequest();
            var client = CreateClient();
            var item = await client.GetFromJsonAsync<AuthorViewModel>($"api/authors/{Uri.EscapeDataString(id)}");
            if (item == null) return NotFound();
            return View(item);
        }

        // GET: /Authors/Create
        [HttpGet]
        public IActionResult Create() => View(new AuthorViewModel());

        // POST: /Authors/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AuthorViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var client = CreateClient();
            var res = await client.PostAsJsonAsync("api/authors", vm);
            if (!res.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, "Failed to create author");
                return View(vm);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: /Authors/Edit/{id}
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return BadRequest();
            var client = CreateClient();
            var item = await client.GetFromJsonAsync<AuthorViewModel>($"api/authors/{Uri.EscapeDataString(id)}");
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: /Authors/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, AuthorViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            if (!string.Equals(id, vm.AuId, StringComparison.Ordinal)) return BadRequest();

            var client = CreateClient();
            var res = await client.PutAsJsonAsync($"api/authors/{Uri.EscapeDataString(id)}", vm);
            if (!res.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, "Failed to update author");
                return View(vm);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: /Authors/Delete/{id}
        [HttpGet]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return BadRequest();
            var client = CreateClient();
            var item = await client.GetFromJsonAsync<AuthorViewModel>($"api/authors/{Uri.EscapeDataString(id)}");
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: /Authors/DeleteConfirmed/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return BadRequest();
            var client = CreateClient();
            var res = await client.DeleteAsync($"api/authors/{Uri.EscapeDataString(id)}");
            if (!res.IsSuccessStatusCode)
            {
                // show delete view with error
                TempData["Error"] = "Failed to delete author";
                return RedirectToAction(nameof(Delete), new { id });
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
