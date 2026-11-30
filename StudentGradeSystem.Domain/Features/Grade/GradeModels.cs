namespace StudentGradeSystem.Domain.Features.Grade;

public sealed record UpsertGradeRequest(int StudentId, int SubjectId, decimal Score);

public sealed record GradeResponseModel(
    int Id,
    int StudentId,
    string StudentName,
    int SubjectId,
    string SubjectName,
    decimal Score);
