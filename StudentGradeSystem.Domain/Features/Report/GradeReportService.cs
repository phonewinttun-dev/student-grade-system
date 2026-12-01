using Microsoft.EntityFrameworkCore;
using StudentGradeSystem.Database.AppDbContextModels;
using StudentGradeSystem.Shared;

namespace StudentGradeSystem.Domain.Features.Report;

public class GradeReportService : IGradeReportService
{
    private readonly AppDbContext _db;
    private readonly IGradeReportExporter _exporter;

    public GradeReportService(AppDbContext db, IGradeReportExporter exporter)
    {
        _db = db;
        _exporter = exporter;
    }

    public async Task<Result<byte[]>> GenerateExcelReportAsync()
    {
        var subjects = await _db.Subjects
            .AsNoTracking()
            .OrderBy(s => s.Code)
            .ToListAsync();

        var students = await _db.Students
            .AsNoTracking()
            .Include(s => s.Grades)
            .OrderBy(s => s.StudentNo)
            .ToListAsync();

        if (students.Count == 0 || subjects.Count == 0)
            return Result<byte[]>.Failure("No student or subject data available to generate the report.");

        var subjectNames = subjects.Select(s => s.Name).ToList();
        List<StudentGradeRow> rows = [];

        foreach (var student in students)
        {
            var gradesBySubjectId = student.Grades.ToDictionary(g => g.SubjectId, g => g.Score);
            Dictionary<string, decimal?> subjectScores = [];
            List<decimal> numericScores = [];

            foreach (var subject in subjects)
            {
                if (gradesBySubjectId.TryGetValue(subject.Id, out var score))
                {
                    subjectScores[subject.Name] = score;
                    numericScores.Add(score);
                }
                else
                {
                    subjectScores[subject.Name] = null;
                }
            }

            decimal total = numericScores.Sum();
            decimal average = GradeCalculator.CalculateAverage(numericScores);
            string letter = GradeCalculator.GetLetterGrade(average);

            rows.Add(new StudentGradeRow(
                student.StudentNo,
                student.Name,
                subjectScores,
                total,
                average,
                letter));
        }

        byte[] fileBytes = _exporter.Export(subjectNames, rows);
        return Result<byte[]>.Success(fileBytes);
    }
}
