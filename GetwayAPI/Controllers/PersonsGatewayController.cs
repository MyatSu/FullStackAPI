using GetwayAPIConfig;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace GetwayAPI.Controllers
{
  
    [ApiController]
[Route("gateway/persons")]
public class PersonsGatewayController : ControllerBase
{
    private readonly HttpClient _client;
    private readonly ExternalApisConfig _config;

    public PersonsGatewayController(
        IHttpClientFactory factory,
        IOptions<ExternalApisConfig> config)
    {
        _client = factory.CreateClient();
        _config = config.Value;
    }

    // GET gateway/persons?firstName=John
    [HttpGet]
    public async Task<IActionResult> Get(string? firstName)
    {
       var url = $"{_config.MainMvcApi}/api/persons";
        //var url = $"http://localhost:5149/api/persons";

        if (!string.IsNullOrWhiteSpace(firstName))
        {
            url += $"?firstName={firstName}";
        }

        var response = await _client.GetAsync(url);
        var json = await response.Content.ReadAsStringAsync();

        return Content(json, "application/json");
    }
}

}
