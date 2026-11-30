using StudentGradeSystem.Shared;

namespace StudentGradeSystem.Domain.Features.Subject;

public sealed class SubjectValidationPolicy
{
    public static Result ValidateCreate(CreateSubjectRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Code))
            return Result.Failure("Subject code is required.");

        if (string.IsNullOrWhiteSpace(request.Name))
            return Result.Failure("Subject name is required.");

        return Result.Success();
    }
}
