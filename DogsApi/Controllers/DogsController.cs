using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using DogsApi.Models;
using DogsApi.Services;

namespace DogsApi.Controllers;

[ApiController]
[Route("api/breeds")]
[Authorize]
public class DogsController : ControllerBase
{
    private readonly IDogsService _service;
    private readonly ILogger<DogsController> _logger;

    public DogsController(IDogsService service, ILogger<DogsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<Dictionary<string, List<string>>>> GetAll()
    {
        try
        {
            return await _service.GetAllAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving breeds");
            return StatusCode(500, "Error retrieving breeds");
        }
    }

    [HttpGet("{breed}")]
    [AllowAnonymous]
    public async Task<ActionResult<DogBreed>> GetByBreed(string breed)
    {
        try
        {
            var dogBreed = await _service.GetByBreedAsync(breed);
            return dogBreed == null ? NotFound() : dogBreed;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving breed {Breed}", breed);
            return StatusCode(500, "Error retrieving breed");
        }
    }

    [HttpPost]
    public async Task<ActionResult<DogBreed>> Create(DogBreed dogBreed)
    {
        _logger.LogInformation("Create breed request received for: {Breed}", dogBreed.Breed);
        _logger.LogInformation("User authenticated: {IsAuthenticated}", User.Identity?.IsAuthenticated);
        
        if (string.IsNullOrWhiteSpace(dogBreed.Breed))
            return BadRequest("Breed name is required");
        
        try
        {
            var created = await _service.CreateAsync(dogBreed);
            return CreatedAtAction(nameof(GetByBreed), new { breed = created.Breed }, created);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating breed");
            return StatusCode(500, "Error creating breed");
        }
    }

    [HttpPut("{breed}")]
    public async Task<IActionResult> Update(string breed, DogBreed dogBreed)
    {
        try
        {
            var updated = await _service.UpdateAsync(breed, dogBreed);
            return updated ? NoContent() : NotFound();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating breed {Breed}", breed);
            return StatusCode(500, "Error updating breed");
        }
    }

    [HttpDelete("{breed}")]
    public async Task<IActionResult> Delete(string breed)
    {
        try
        {
            var deleted = await _service.DeleteAsync(breed);
            return deleted ? NoContent() : NotFound();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting breed {Breed}", breed);
            return StatusCode(500, "Error deleting breed");
        }
    }
}
