namespace StudentGradeSystem.Domain.Features.Subject;

public class CreateSubjectRequest
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public sealed record SubjectResponseModel(int Id, string Code, string Name);
