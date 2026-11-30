namespace StudentGradeSystem.Domain.Features.Student;

public sealed record CreateStudentRequest(string StudentNo, string Name);

public sealed record StudentResponseModel(int Id, string StudentNo, string Name);
