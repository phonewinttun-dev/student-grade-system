using Microsoft.EntityFrameworkCore;
using StudentGradeSystem.Database.AppDbContextModels;
using StudentGradeSystem.Shared;

namespace StudentGradeSystem.Domain.Features.Student;

public class StudentService(AppDbContext db) : IStudentService
{
    public async Task<Result<List<StudentResponseModel>>> GetAllAsync()
    {
        var students = await db.Students
            .AsNoTracking()
            .OrderBy(s => s.StudentNo)
            .Select(s => new StudentResponseModel(s.Id, s.StudentNo, s.Name))
            .ToListAsync();

        return Result<List<StudentResponseModel>>.Success(students);
    }

    public async Task<Result<StudentResponseModel>> GetByIdAsync(int id)
    {
        var student = await db.Students
            .AsNoTracking()
            .Where(s => s.Id == id)
            .Select(s => new StudentResponseModel(s.Id, s.StudentNo, s.Name))
            .FirstOrDefaultAsync();

        if (student is null)
            return Result<StudentResponseModel>.Failure($"Student with ID {id} not found.");

        return Result<StudentResponseModel>.Success(student);
    }

    public async Task<Result<StudentResponseModel>> CreateAsync(CreateStudentRequest request)
    {
        var validation = StudentValidationPolicy.ValidateCreate(request);
        if (validation.IsFailure)
            return Result<StudentResponseModel>.Failure(validation.Message);

        var studentNo = request.StudentNo.Trim();
        var name = request.Name.Trim();

        var exists = await db.Students.AnyAsync(s => s.StudentNo == studentNo);
        if (exists)
            return Result<StudentResponseModel>.Failure($"Student number '{studentNo}' already exists.");

        var entity = new TblStudent
        {
            StudentNo = studentNo,
            Name = name
        };

        db.Students.Add(entity);
        await db.SaveChangesAsync();

        var model = new StudentResponseModel(entity.Id, entity.StudentNo, entity.Name);
        return Result<StudentResponseModel>.Success(model, "Student created successfully.");
    }
}
