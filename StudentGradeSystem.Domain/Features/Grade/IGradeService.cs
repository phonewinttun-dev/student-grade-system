using StudentGradeSystem.Shared;

namespace StudentGradeSystem.Domain.Features.Grade;

public interface IGradeService
{
    Task<Result<List<GradeResponseModel>>> GetAllAsync();
    Task<Result<List<GradeResponseModel>>> GetByStudentIdAsync(int studentId);
    Task<Result<GradeResponseModel>> UpsertAsync(UpsertGradeRequest request);
}
