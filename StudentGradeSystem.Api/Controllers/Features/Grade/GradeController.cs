using Microsoft.AspNetCore.Mvc;
using StudentGradeSystem.Domain.Features.Grade;

namespace StudentGradeSystem.Api.Controllers.Features.Grade;

[Route("api/[controller]")]
[ApiController]
public class GradeController(IGradeService gradeService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await gradeService.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("student/{studentId:int}")]
    public async Task<IActionResult> GetByStudentId(int studentId)
    {
        var result = await gradeService.GetByStudentIdAsync(studentId);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpPost]
    public async Task<IActionResult> Upsert([FromBody] UpsertGradeRequest request)
    {
        var result = await gradeService.UpsertAsync(request);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
