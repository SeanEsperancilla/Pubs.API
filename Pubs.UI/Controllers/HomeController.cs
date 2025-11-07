using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;
using Pubs.API.Models;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Pubs.UI.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHttpClientFactory _httpFactory;
        private const string ClientName = "PubsApi";

        public HomeController(IHttpClientFactory httpFactory)
        {
            _httpFactory = httpFactory;
        }

        private HttpClient CreateClient() => _httpFactory.CreateClient(ClientName);

        // GET: /
        public IActionResult Index() => View();

        // GET: /Home/Dashboard
        // Shows quick counts for main entities by calling the API.
        public async Task<IActionResult> Dashboard()
        {
            var client = CreateClient();

            // parallel requests for basic counts
            var authorsTask = client.GetFromJsonAsync<IEnumerable<Author>>("api/authors");
            var titlesTask = client.GetFromJsonAsync<IEnumerable<Title>>("api/titles");
            var publishersTask = client.GetFromJsonAsync<IEnumerable<Publisher>>("api/publishers");
            var storesTask = client.GetFromJsonAsync<IEnumerable<Store>>("api/stores");

            await Task.WhenAll(authorsTask, titlesTask, publishersTask, storesTask);

            var model = new DashboardViewModel
            {
                AuthorsCount = (authorsTask.Result as ICollection<Author>)?.Count ?? (authorsTask.Result != null ? System.Linq.Enumerable.Count(authorsTask.Result) : 0),
                TitlesCount = (titlesTask.Result as ICollection<Title>)?.Count ?? (titlesTask.Result != null ? System.Linq.Enumerable.Count(titlesTask.Result) : 0),
                PublishersCount = (publishersTask.Result as ICollection<Publisher>)?.Count ?? (publishersTask.Result != null ? System.Linq.Enumerable.Count(publishersTask.Result) : 0),
                StoresCount = (storesTask.Result as ICollection<Store>)?.Count ?? (storesTask.Result != null ? System.Linq.Enumerable.Count(storesTask.Result) : 0)
            };

            return View(model);
        }
    }

    // simple view model used by Dashboard
    public class DashboardViewModel
    {
        public int AuthorsCount { get; set; }
        public int TitlesCount { get; set; }
        public int PublishersCount { get; set; }
        public int StoresCount { get; set; }
    }
}
