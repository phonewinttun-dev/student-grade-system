using StudentGradeSystem.Shared;

namespace StudentGradeSystem.Domain.Features.Grade;

public sealed class GradeValidationPolicy
{
    public static Result ValidateUpsert(UpsertGradeRequest request)
    {
        if (request.StudentId <= 0)
            return Result.Failure("Valid StudentId is required.");

        if (request.SubjectId <= 0)
            return Result.Failure("Valid SubjectId is required.");

        if (request.Score < 0 || request.Score > 100)
            return Result.Failure("Score must be between 0 and 100.");

        return Result.Success();
    }
}
