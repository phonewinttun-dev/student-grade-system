using Microsoft.EntityFrameworkCore;
using StudentGradeSystem.Database.AppDbContextModels;
using StudentGradeSystem.Shared;

namespace StudentGradeSystem.Domain.Features.Subject;

public class SubjectService : ISubjectService
{
    private readonly AppDbContext _db;

    public SubjectService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Result<List<SubjectResponseModel>>> GetAllAsync()
    {
        var subjects = await _db.Subjects
            .AsNoTracking()
            .OrderBy(s => s.Code)
            .Select(s => new SubjectResponseModel(s.Id, s.Code, s.Name))
            .ToListAsync();

        return Result<List<SubjectResponseModel>>.Success(subjects);
    }

    public async Task<Result<SubjectResponseModel>> GetByIdAsync(int id)
    {
        var subject = await _db.Subjects
            .AsNoTracking()
            .Where(s => s.Id == id)
            .Select(s => new SubjectResponseModel(s.Id, s.Code, s.Name))
            .FirstOrDefaultAsync();

        if (subject is null)
            return Result<SubjectResponseModel>.Failure($"Subject with ID {id} not found.");

        return Result<SubjectResponseModel>.Success(subject);
    }

    public async Task<Result<SubjectResponseModel>> CreateAsync(CreateSubjectRequest request)
    {
        var validation = SubjectValidationPolicy.ValidateCreate(request);
        if (validation.IsFailure)
            return Result<SubjectResponseModel>.Failure(validation.Message);

        var code = request.Code.Trim().ToUpperInvariant();
        var name = request.Name.Trim();

        var exists = await _db.Subjects.AnyAsync(s => s.Code == code);
        if (exists)
            return Result<SubjectResponseModel>.Failure($"Subject code '{code}' already exists.");

        var entity = new TblSubject
        {
            Code = code,
            Name = name
        };

        _db.Subjects.Add(entity);
        await _db.SaveChangesAsync();

        var model = new SubjectResponseModel(entity.Id, entity.Code, entity.Name);
        return Result<SubjectResponseModel>.Success(model, "Subject created successfully.");
    }
}
