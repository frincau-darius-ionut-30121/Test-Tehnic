using Microsoft.AspNetCore.Mvc;
using Siemens.Internship2026.GradeBook.Interfaces;
namespace Siemens.Internship2026.GradeBook.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GradeController : ControllerBase
{
    private readonly IGradeService _gradeService;
    private readonly ILogger<GradeController> _logger;

  
    public GradeController(IGradeService gradeService, ILogger<GradeController> logger)
    {
        _gradeService = gradeService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetFiltered([FromQuery] int n)
    {
        
        _logger.LogInformation("GET api/item called with parameter N={N}", n);

        if (n <= 0)
        {
            return BadRequest("N must be a positive integer.");
        }

        
        var filteredGrades = await _gradeService.GetFilteredGradesAsync(n);

        return Ok(filteredGrades);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        _logger.LogInformation("GET api/item/{Id} called", id);

        if (id <= 0)
        {
            _logger.LogWarning("Invalid id: {Id}", id);
            return BadRequest("Id must be a positive integer.");
        }

       
        var grade = await _gradeService.GetGradeByIdAsync(id);

        if (grade == null)
        {
            _logger.LogInformation("Grade {Id} not found", id);
            return NotFound($"Grade with Id {id} was not found.");
        }

        return Ok(grade);
    }
}