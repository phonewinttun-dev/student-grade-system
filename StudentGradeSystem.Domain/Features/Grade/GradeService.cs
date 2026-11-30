using Microsoft.EntityFrameworkCore;
using StudentGradeSystem.Database.AppDbContextModels;
using StudentGradeSystem.Shared;

namespace StudentGradeSystem.Domain.Features.Grade;

public class GradeService(AppDbContext db) : IGradeService
{
    public async Task<Result<List<GradeResponseModel>>> GetAllAsync()
    {
        var grades = await db.Grades
            .AsNoTracking()
            .OrderBy(g => g.Student.StudentNo)
            .ThenBy(g => g.Subject.Code)
            .Select(g => new GradeResponseModel(
                g.Id,
                g.StudentId,
                g.Student.Name,
                g.SubjectId,
                g.Subject.Name,
                g.Score))
            .ToListAsync();

        return Result<List<GradeResponseModel>>.Success(grades);
    }

    public async Task<Result<List<GradeResponseModel>>> GetByStudentIdAsync(int studentId)
    {
        var studentExists = await db.Students.AnyAsync(s => s.Id == studentId);
        if (!studentExists)
            return Result<List<GradeResponseModel>>.Failure($"Student with ID {studentId} not found.");

        var grades = await db.Grades
            .AsNoTracking()
            .Where(g => g.StudentId == studentId)
            .OrderBy(g => g.Subject.Code)
            .Select(g => new GradeResponseModel(
                g.Id,
                g.StudentId,
                g.Student.Name,
                g.SubjectId,
                g.Subject.Name,
                g.Score))
            .ToListAsync();

        return Result<List<GradeResponseModel>>.Success(grades);
    }

    public async Task<Result<GradeResponseModel>> UpsertAsync(UpsertGradeRequest request)
    {
        var validation = GradeValidationPolicy.ValidateUpsert(request);
        if (validation.IsFailure)
            return Result<GradeResponseModel>.Failure(validation.Message);

        var student = await db.Students.FindAsync(request.StudentId);
        if (student is null)
            return Result<GradeResponseModel>.Failure($"Student with ID {request.StudentId} not found.");

        var subject = await db.Subjects.FindAsync(request.SubjectId);
        if (subject is null)
            return Result<GradeResponseModel>.Failure($"Subject with ID {request.SubjectId} not found.");

        var existing = await db.Grades
            .FirstOrDefaultAsync(g => g.StudentId == request.StudentId && g.SubjectId == request.SubjectId);

        if (existing is null)
        {
            existing = new TblGrade
            {
                StudentId = request.StudentId,
                SubjectId = request.SubjectId,
                Score = request.Score
            };
            db.Grades.Add(existing);
        }
        else
        {
            existing.Score = request.Score;
        }

        await db.SaveChangesAsync();

        var model = new GradeResponseModel(
            existing.Id,
            student.Id,
            student.Name,
            subject.Id,
            subject.Name,
            existing.Score);

        return Result<GradeResponseModel>.Success(model, "Grade saved successfully.");
    }
}
