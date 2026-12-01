namespace StudentGradeSystem.Domain.Features.Student;

public class CreateStudentRequest
{
    public string StudentNo { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public sealed record StudentResponseModel(int Id, string StudentNo, string Name);
