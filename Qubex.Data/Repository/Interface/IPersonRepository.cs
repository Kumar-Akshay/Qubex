using Qubex.Data.Entities.Person;

namespace Qubex.Data.Repository.Interface;

public interface IPersonRepository
{
    public Task<IEnumerable<Person>> GetAll();
    public Task<Person?> GetById(Guid id);
    public Person Add(Person person);
    public Person Update(Person person);
    public void Delete(Guid id);
}