namespace StudentGradeSystem.Domain.Features.Subject;

public sealed record CreateSubjectRequest(string Code, string Name);

public sealed record SubjectResponseModel(int Id, string Code, string Name);
