using Microsoft.AspNetCore.Mvc;
using StudentGradeSystem.Domain.Features.Grade;

namespace StudentGradeSystem.Api.Controllers.Features.Grade;

[Route("api/[controller]")]
[ApiController]
public class GradeController : ControllerBase
{
    private readonly IGradeService _gradeService;

    public GradeController(IGradeService gradeService)
    {
        _gradeService = gradeService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _gradeService.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("student/{studentId:int}")]
    public async Task<IActionResult> GetByStudentId(int studentId)
    {
        var result = await _gradeService.GetByStudentIdAsync(studentId);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpPost]
    public async Task<IActionResult> Upsert([FromBody] UpsertGradeRequest request)
    {
        var result = await _gradeService.UpsertAsync(request);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
