
using MainMvcProject.Data;
using MainMvcProject.Interfaces;
using MainMvcProject.Models;
using Microsoft.EntityFrameworkCore;

namespace MainMvcProject.Repositories
{
    public class PersonRepository : IPersonRepository
    {
        private readonly AppDbContext _context;
        public PersonRepository (AppDbContext context)
        {
            _context = context;
        }
        public IEnumerable<Person> GetAll()
        => _context.Persons.ToList();

public async Task<IEnumerable<Person>> GetAllAsync(string? firstName)
        {
            var query =  _context.Persons.AsQueryable();
            if (!string.IsNullOrWhiteSpace(firstName))
            {
                query = query.Where (p=> p.FirstName.Contains(firstName));
            }
            return await query.ToListAsync();
        }


        public  Person? GetPersonById(int id) 
        => _context.Persons.Find(id);

        public void AddPerson(Person person)
        => _context.Persons.Add(person);
        public void UpdatePerson(Person person)
        => _context.Persons.Update(person);

         public void DeletePerson(int id)
    {
        var person = GetPersonById(id);
        if (person != null)
            _context.Persons.Remove(person);
    }
        public void Save() 
        => _context.SaveChanges();


    }
    
} 