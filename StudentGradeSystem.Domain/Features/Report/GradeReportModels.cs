namespace StudentGradeSystem.Domain.Features.Report;

public sealed record StudentGradeRow(
    string StudentNo,
    string Name,
    Dictionary<string, decimal?> SubjectScores,
    decimal Total,
    decimal Average,
    string Letter);
