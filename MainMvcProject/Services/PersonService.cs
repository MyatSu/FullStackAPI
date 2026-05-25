using AutoMapper;
using MainMvcProject.DTOs;
using MainMvcProject.Interfaces;
using MainMvcProject.Models;

namespace MainMvcProject.Services
{
    
public class PersonService : IPersonService
{
    private readonly IPersonRepository _repo;
    private readonly IMapper _mapper;

    public PersonService(IPersonRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public IEnumerable<PersonDto> GetAll()
        => _mapper.Map<IEnumerable<PersonDto>>(_repo.GetAll());

 public async Task<IEnumerable<PersonDto>> GetAllAsync(string? firstName)
        {
            var persons = await _repo.GetAllAsync(firstName);
            return _mapper.Map<IEnumerable<PersonDto>>(persons);
        }
    public PersonDto? GetById(int id)
        => _mapper.Map<PersonDto>(_repo.GetPersonById(id));

    public PersonDto Create(PersonDto dto)
    {
        var entity = _mapper.Map<Person>(dto);
        _repo.AddPerson(entity);
        _repo.Save();
        return _mapper.Map<PersonDto>(entity);
    }

    public void Update(PersonDto dto)
    {
        var entity = _mapper.Map<Person>(dto);
        _repo.UpdatePerson(entity);
        _repo.Save();
    }

    public void Delete(int id)
        => _repo.DeletePerson(id);
}

}