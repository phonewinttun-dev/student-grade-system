using StudentGradeSystem.Shared;

namespace StudentGradeSystem.Domain.Features.Report;

public interface IGradeReportService
{
    Task<Result<byte[]>> GenerateExcelReportAsync();
}
