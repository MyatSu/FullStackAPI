using MainMvcProject.DTOs;
using MainMvcProject.Models;

namespace MainMvcProject.Interfaces  {
    public interface IPersonService
{
    IEnumerable<PersonDto> GetAll();
    Task<IEnumerable<PersonDto>> GetAllAsync(string? firstName);
    PersonDto? GetById(int id);
    PersonDto Create(PersonDto dto);
    void Update(PersonDto dto);
    void Delete(int id);
}

}