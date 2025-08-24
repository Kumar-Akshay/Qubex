using Qubex.Data.Entities.Person;

namespace Qubex.Model.ViewModel;
 
public class PersonViewModel
{
    public Guid Id { get; set; }
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    
    public bool IsDeleted { get; set; }
    public bool IsActive { get; set; }

    public PersonViewModel ToDto(Person person)
    {
        return new PersonViewModel()
        {
            Id = person.Id,
            FullName = person.FullName,
            Email = person.Email,
            PhoneNumber = person.PhoneNumber,
            IsDeleted = person.IsDeleted,
            IsActive = person.IsActive,
        };
    }
    
    public List<PersonViewModel> ToDto(List<Person> persons)
    {
        var allPersons = new List<PersonViewModel>();
        persons.ForEach(p => allPersons.Add(ToDto(p)));
        return allPersons;
    }
    
}