using AutoMapper;
using MainMvcProject.DTOs;
using MainMvcProject.Interfaces;
using MainMvcProject.Models;
using MainMvcProject.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MainMvcProject.Controllers
{
    public class PersonsController : Controller
{
    private readonly IPersonService _service;
    private readonly IMapper _mapper;

    public PersonsController(IPersonService service, IMapper mapper)
    {
        _service = service;
        _mapper = mapper;
    }

    public IActionResult Index()
    {
        var dtos = _service.GetAll();
        var vm = _mapper.Map<IEnumerable<PersonViewModel>>(dtos);
        return View(vm);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(PersonViewModel vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        var dto = _mapper.Map<PersonDto>(vm);
        _service.Create(dto);
        return RedirectToAction(nameof(Index));
    }
}


}