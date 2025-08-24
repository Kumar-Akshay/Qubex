using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Qubex.Data.Repository.Interface;
using Qubex.Model.ViewModel;

namespace Qubex.Person.Controllers;

[ApiController()]
[Route("api/[controller]")]
public class PersonController : Controller
{
    private readonly ILogger<PersonController> _logger;
    private readonly IPersonRepository _personRepository;
    public PersonController(ILogger<PersonController> logger, IPersonRepository personRepository)
    {
        ArgumentNullException.ThrowIfNull(nameof(logger));
        ArgumentNullException.ThrowIfNull(nameof(personRepository));
        
        _logger = logger;
        _personRepository = personRepository;
    }


    [HttpGet]
    [DisableRateLimiting]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAll()
    {
        //var allPerson =  await _personRepository.GetAll();
        return Ok();
    }
    
    [HttpGet("get")]
    [EnableRateLimiting("fixed")]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetById([FromQuery] Guid id)
    {
        if (id == Guid.Empty)
            return BadRequest();
        
        // var person = await _personRepository.GetById(id);
        // if (person == null)
        // {
        //     return NotFound();
        // }
        // return Ok(person);
        return Ok();
    }
    
    [HttpPost("post")]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    
    public IActionResult Post([FromBody] PersonViewModel  personModel)
    {
        return CreatedAtAction("GetById", new { id = personModel.Id }, personModel);
    }
    
    
    [HttpPut("update")]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Put([FromQuery] Guid id,[FromBody] PersonViewModel  personModel)
    {
        return NoContent();
    }
    
    [HttpPatch("patch")]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Put()
    {
        return NoContent();
    }
    
    [HttpDelete("delete")]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Delete()
    {
        return NoContent();
    }
}