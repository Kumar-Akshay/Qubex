using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Qubex.Data.Config;
using Qubex.Data.Entities.Person;

namespace Qubex.Data.DbContext;

public class PersonDbContext : Microsoft.EntityFrameworkCore.DbContext
{ 
    public DbSet<Person> Persons { get; set; }

    // ReSharper disable once ConvertToPrimaryConstructor
    public PersonDbContext(DbContextOptions<PersonDbContext> options) : base(options)
    {
        
    }
}