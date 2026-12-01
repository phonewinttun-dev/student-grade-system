namespace StudentGradeSystem.Domain.Features.Grade;

public class UpsertGradeRequest
{
    public int StudentId { get; set; }
    public int SubjectId { get; set; }
    public decimal Score { get; set; }
}

public sealed record GradeResponseModel(
    int Id,
    int StudentId,
    string StudentName,
    int SubjectId,
    string SubjectName,
    decimal Score);
