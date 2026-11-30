using Microsoft.AspNetCore.Mvc;
using StudentGradeSystem.Domain.Features.Report;

namespace StudentGradeSystem.Api.Controllers.Features.Report;

[Route("api/[controller]")]
[ApiController]
public class ReportController(IGradeReportService reportService) : ControllerBase
{
    private const string ExcelContentType =
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    [HttpGet("grades")]
    public async Task<IActionResult> ExportGrades()
    {
        var result = await reportService.GenerateExcelReportAsync();
        if (result.IsFailure || result.Data is null)
            return BadRequest(result);

        var fileName = $"GradeReport_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
        return File(result.Data, ExcelContentType, fileName);
    }
}
