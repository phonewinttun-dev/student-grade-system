using StudentGradeSystem.Shared;

namespace StudentGradeSystem.Domain.Features.Student;

public interface IStudentService
{
    Task<Result<List<StudentResponseModel>>> GetAllAsync();
    Task<Result<StudentResponseModel>> GetByIdAsync(int id);
    Task<Result<StudentResponseModel>> CreateAsync(CreateStudentRequest request);
}
