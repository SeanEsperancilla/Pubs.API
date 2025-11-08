using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;
using Pubs.API.Models;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;
using System.Linq;
using Microsoft.AspNetCore.Http;

namespace Pubs.UI.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHttpClientFactory _httpFactory;
        private const string ClientName = "PubsApi";
        private const string TokenCookieName = "PubsApiToken";

        public HomeController(IHttpClientFactory httpFactory) => _httpFactory = httpFactory;

        private HttpClient CreateClient() => _httpFactory.CreateClient(ClientName);

        // Home index (shows links + login/register links)
        public IActionResult Index() => View();

        // Dashboard shows counts for all tables
        public async Task<IActionResult> Dashboard()
        {
            var client = CreateClient();

            var authorsTask = client.GetFromJsonAsync<IEnumerable<Author>>("api/authors");
            var titlesTask = client.GetFromJsonAsync<IEnumerable<Title>>("api/titles");
            var publishersTask = client.GetFromJsonAsync<IEnumerable<Publisher>>("api/publishers");
            var storesTask = client.GetFromJsonAsync<IEnumerable<Store>>("api/stores");
            var salesTask = client.GetFromJsonAsync<IEnumerable<Sale>>("api/sales");
            var titleauthorsTask = client.GetFromJsonAsync<IEnumerable<Titleauthor>>("api/titleauthor");
            var royschedsTask = client.GetFromJsonAsync<IEnumerable<Roysched>>("api/roysched");
            var discountsTask = client.GetFromJsonAsync<IEnumerable<Discount>>("api/discounts");
            var jobsTask = client.GetFromJsonAsync<IEnumerable<Job>>("api/jobs");
            var pubinfosTask = client.GetFromJsonAsync<IEnumerable<PubInfo>>("api/pubinfo");
            var employeesTask = client.GetFromJsonAsync<IEnumerable<Employee>>("api/employee");

            await Task.WhenAll(
                authorsTask, titlesTask, publishersTask, storesTask,
                salesTask, titleauthorsTask, royschedsTask, discountsTask,
                jobsTask, pubinfosTask, employeesTask
            );

            int SafeCount<T>(Task<IEnumerable<T>> t) => t.Result == null ? 0 : (t.Result as ICollection<T>)?.Count ?? t.Result.Count();

            var model = new FullDashboardViewModel
            {
                Authors = SafeCount(authorsTask),
                Titles = SafeCount(titlesTask),
                Publishers = SafeCount(publishersTask),
                Stores = SafeCount(storesTask),
                Sales = SafeCount(salesTask),
                TitleAuthors = SafeCount(titleauthorsTask),
                Royscheds = SafeCount(royschedsTask),
                Discounts = SafeCount(discountsTask),
                Jobs = SafeCount(jobsTask),
                PubInfos = SafeCount(pubinfosTask),
                Employees = SafeCount(employeesTask)
            };

            return View(model);
        }

        // GET: /Home/Login
        [HttpGet]
        public IActionResult Login(string returnUrl = "/")
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());
        }

        // POST: /Home/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel vm, string returnUrl = "/")
        {
            if (!ModelState.IsValid) return View(vm);

            var client = CreateClient();
            var res = await client.PostAsJsonAsync("api/auth/login", new { Email = vm.Email, Password = vm.Password });

            if (!res.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, "Invalid credentials");
                return View(vm);
            }

            var payload = await res.Content.ReadFromJsonAsync<TokenResponse>();
            if (payload?.token == null)
            {
                ModelState.AddModelError(string.Empty, "Login failed");
                return View(vm);
            }

            // store token in secure HttpOnly cookie (server-side usage by ApiTokenHandler)
            Response.Cookies.Append(TokenCookieName, payload.token, new CookieOptions
            {
                HttpOnly = true,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddMinutes(60)
            });

            return LocalRedirect(returnUrl);
        }

        // GET: /Home/Register
        [HttpGet]
        public IActionResult Register() => View(new RegisterViewModel());

        // POST: /Home/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            if (vm.Password != vm.ConfirmPassword)
            {
                ModelState.AddModelError(string.Empty, "Passwords do not match");
                return View(vm);
            }

            var client = CreateClient();
            var res = await client.PostAsJsonAsync("api/auth/register", new { Email = vm.Email, Password = vm.Password });

            if (!res.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, "Registration failed");
                return View(vm);
            }

            // After successful registration redirect to login
            return RedirectToAction(nameof(Login));
        }

        // /Home/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            Response.Cookies.Delete(TokenCookieName);
            return RedirectToAction(nameof(Index));
        }


        // dashboard view model (unchanged)
        public class FullDashboardViewModel
        {
            public int Authors { get; set; }
            public int Titles { get; set; }
            public int Publishers { get; set; }
            public int Stores { get; set; }
            public int Sales { get; set; }
            public int TitleAuthors { get; set; }
            public int Royscheds { get; set; }
            public int Discounts { get; set; }
            public int Jobs { get; set; }
            public int PubInfos { get; set; }
            public int Employees { get; set; }
        }

        // view models used by the home auth flows
        public class LoginViewModel
        {
            public string Email { get; set; }
            public string Password { get; set; }
        }

        public class RegisterViewModel
        {
            public string Email { get; set; }
            public string Password { get; set; }
            public string ConfirmPassword { get; set; }
        }

        // token response POCO matches API { token = "..." }
        public class TokenResponse { public string token { get; set; } }
    }
    public class RegisterViewModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
    }
    public class LoginViewModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
    public class FullDashboardViewModel
    {
        public int Authors { get; set; }
        public int Titles { get; set; }
        public int Publishers { get; set; }
        public int Stores { get; set; }
        public int Sales { get; set; }
        public int TitleAuthors { get; set; }
        public int Royscheds { get; set; }
        public int Discounts { get; set; }
        public int Jobs { get; set; }
        public int PubInfos { get; set; }
        public int Employees { get; set; }
    }
}

