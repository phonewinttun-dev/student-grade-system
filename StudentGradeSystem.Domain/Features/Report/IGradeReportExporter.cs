namespace StudentGradeSystem.Domain.Features.Report;

public interface IGradeReportExporter
{
    byte[] Export(IReadOnlyList<string> subjectNames, IReadOnlyList<StudentGradeRow> rows);
}
