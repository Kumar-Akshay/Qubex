using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Qubex.Data.Entities.Person;
using Qubex.Data.Repository.Interface;
using Qubex.Model.ViewModel;
using Qubex.Service.Services.Interface;

namespace Qubex.Service.Services;

public class PersonService : IPersonService
{
    private readonly ILogger<PersonService> _logger;
    private readonly IPersonRepository _personRepository;
    public PersonService(ILogger<PersonService> logger, IPersonRepository personRepository)
    {
        ArgumentNullException.ThrowIfNull(logger);
        ArgumentNullException.ThrowIfNull(personRepository);
        
        _logger = logger;
        _personRepository = personRepository;
    }

    public async Task<IEnumerable<PersonViewModel>> GetAll()
    {
        var allPerson =  await _personRepository.GetAll().ConfigureAwait(false);
        var personViewModel = new PersonViewModel();
        return personViewModel.ToDto(allPerson.ToList());
    }
    
    public async Task<PersonViewModel?> GetById(Guid id)
    {
        var person = await _personRepository.GetById(id);
        var personViewModel = new PersonViewModel();
        if (person != null) 
            return personViewModel.ToDto(person);
        return null;
    }

    public PersonViewModel Post(PersonViewModel person)
    {
        throw new NotImplementedException();
    }

    public PersonViewModel Update(Guid id, PersonViewModel person)
    {
        throw new NotImplementedException();
    }

    public PersonViewModel Delete(Guid id)
    {
        throw new NotImplementedException();
    }
}