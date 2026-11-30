using StudentGradeSystem.Shared;

namespace StudentGradeSystem.Domain.Features.Student;

public sealed class StudentValidationPolicy
{
    public static Result ValidateCreate(CreateStudentRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.StudentNo))
            return Result.Failure("Student number is required.");

        if (string.IsNullOrWhiteSpace(request.Name))
            return Result.Failure("Student name is required.");

        return Result.Success();
    }
}
