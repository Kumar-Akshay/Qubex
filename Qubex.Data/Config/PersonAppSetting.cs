using Microsoft.Extensions.Configuration;

namespace Qubex.Data.Config;

public class PersonAppSetting
{
    private string? ConnectionString { get; set; }

    public PersonAppSetting(IConfiguration configuration)
    {
        var config = configuration ?? throw new ArgumentNullException(nameof(configuration));
        ConnectionString = config.GetConnectionString("DefaultConnection");
    }
    
    public string? GetConnectionString()
    {
        return ConnectionString;
    }
}