using Microsoft.Extensions.Logging;
using Qubex.Data.Entities.Person;
using Qubex.Model.ViewModel;

namespace Qubex.Service.Services.Interface;

public interface IPersonService
{
    public Task<IEnumerable<PersonViewModel>> GetAll();
    public Task<PersonViewModel?> GetById(Guid id);
    public PersonViewModel Post(PersonViewModel person);
    public PersonViewModel Update(Guid id, PersonViewModel person);
    public PersonViewModel Delete(Guid id);
}