using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StudentGradeSystem.Database;
using StudentGradeSystem.Database.AppDbContextModels;
using StudentGradeSystem.Domain.Features.Grade;
using StudentGradeSystem.Domain.Features.Report;
using StudentGradeSystem.Domain.Features.Student;
using StudentGradeSystem.Domain.Features.Subject;

namespace StudentGradeSystem.Domain;

public static class FeatureManager
{
    public static void AddDomain(this WebApplicationBuilder builder)
    {
        var connectionString = builder.Configuration.GetConnectionString("DbConnection")
            ?? throw new InvalidOperationException("Connection string 'DbConnection' is missing in appsettings.json.");

        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(connectionString));

        builder.Services.AddScoped<IStudentService, StudentService>();
        builder.Services.AddScoped<ISubjectService, SubjectService>();
        builder.Services.AddScoped<IGradeService, GradeService>();
        builder.Services.AddScoped<IGradeReportExporter, ExcelGradeReportExporter>();
        builder.Services.AddScoped<IGradeReportService, GradeReportService>();

        var dbOptions = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connectionString)
            .Options;

        using var db = new AppDbContext(dbOptions);
        DbInitializer.Initialize(db);
    }
}
