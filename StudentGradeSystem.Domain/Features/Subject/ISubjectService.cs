using StudentGradeSystem.Shared;

namespace StudentGradeSystem.Domain.Features.Subject;

public interface ISubjectService
{
    Task<Result<List<SubjectResponseModel>>> GetAllAsync();
    Task<Result<SubjectResponseModel>> GetByIdAsync(int id);
    Task<Result<SubjectResponseModel>> CreateAsync(CreateSubjectRequest request);
}
