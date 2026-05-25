using MainMvcProject.DTOs;
using MainMvcProject.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MainMvcProject.Controllers.Api;

[ApiController]
[Route("api/persons")]
public class PersonsApiController : ControllerBase
{
    private readonly IPersonService _service;

    public PersonsApiController(IPersonService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetAll()
        => Ok(_service.GetAll());

    [HttpGet("{id}")]
    public async Task<IActionResult> Get([FromQuery] String? FirstName){
        var persons = await _service.GetAllAsync(FirstName);
        return Ok(persons);
    }

    [HttpPost]
    public IActionResult Create(PersonDto dto)
    {
        _service.Create(dto);
        return Ok();
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, PersonDto dto)
    {
        dto.Id = id;
        _service.Update(dto);
        return Ok();

    }

[HttpDelete("{id}")]
public IActionResult Delete(int id)
    {
        _service.Delete(id);
        return Ok();
    }


}
