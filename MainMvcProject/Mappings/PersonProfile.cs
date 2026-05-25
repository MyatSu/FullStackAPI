using AutoMapper;
using MainMvcProject.DTOs;
using MainMvcProject.Models;
using MainMvcProject.ViewModels;

namespace MainMvcProject.Mappings;

public class PersonProfile : Profile
{
    public PersonProfile()
    {
        CreateMap<Person,PersonDto>().ReverseMap();
          // DTO ↔ ViewModel (MVC)
        CreateMap<PersonDto, PersonViewModel>().ReverseMap();
    }
}