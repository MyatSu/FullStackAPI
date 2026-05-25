using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using System.Text.Json;

namespace SmallProject.Controllers
{
   public class HomeController : Controller
{
    private readonly HttpClient _http;

    public HomeController(IHttpClientFactory factory)
    {
        _http = factory.CreateClient();
    }

    // GET – load all
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var json = await _http.GetStringAsync(
            "http://localhost:5187/gateway/persons"
        );

        ViewBag.Result = JsonDocument.Parse(json).RootElement;
        return View();
    }

    // POST – filter by first name
    [HttpPost]
    public async Task<IActionResult> Index(string firstName)
    {
        var json = await _http.GetStringAsync(
            $"http://localhost:5187/gateway/persons?firstName={firstName}"
        );

        ViewBag.Result = JsonDocument.Parse(json).RootElement;
        return View();
    }
}
}