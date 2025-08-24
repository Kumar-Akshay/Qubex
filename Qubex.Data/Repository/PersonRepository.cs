using Microsoft.EntityFrameworkCore;
using Qubex.Data.DbContext;
using Qubex.Data.Entities.Person;
using Qubex.Data.Repository.Interface;

namespace Qubex.Data.Repository;

public class PersonRepository : IPersonRepository
{
    private PersonDbContext  _dbContext;

    // ReSharper disable once ConvertToPrimaryConstructor
    public PersonRepository(PersonDbContext context)
    {
        this._dbContext = context;
    }

    public async Task<IEnumerable<Person>> GetAll()
    {
        var allPersons = await _dbContext.Persons.Where(p=>p.IsActive && !p.IsDeleted).ToListAsync();
        return allPersons;
    }

    public async Task<Person?> GetById(Guid id)
    {
        if (id == Guid.Empty)
        {
            return null;
        }
        return await _dbContext.Persons.FirstOrDefaultAsync(p => p.IsActive && !p.IsDeleted && p.Id == id) ?? throw new NullReferenceException();
    }

    public Person Add(Person person)
    {
        throw new NotImplementedException();
    }

    public Person Update(Person person)
    {
        throw new NotImplementedException();
    }

    public void Delete(Guid id)
    {
        throw new NotImplementedException();
    }
}