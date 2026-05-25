using MainMvcProject.Models;
using Microsoft.EntityFrameworkCore;

namespace MainMvcProject.Interfaces  {
    public interface IPersonRepository
    {
        IEnumerable<Person> GetAll();
        Task<IEnumerable<Person>> GetAllAsync(string? firstName);

        Person? GetPersonById(int id);
        void AddPerson(Person person);
        void UpdatePerson(Person person);
        void DeletePerson(int id);
        void Save();
    }

}