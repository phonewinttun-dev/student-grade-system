using Microsoft.EntityFrameworkCore;

namespace StudentGradeSystem.Database.AppDbContextModels;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<TblStudent> Students => Set<TblStudent>();
    public DbSet<TblSubject> Subjects => Set<TblSubject>();
    public DbSet<TblGrade> Grades => Set<TblGrade>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TblStudent>(entity =>
        {
            entity.HasIndex(s => s.StudentNo).IsUnique();
        });

        modelBuilder.Entity<TblSubject>(entity =>
        {
            entity.HasIndex(s => s.Code).IsUnique();
        });

        modelBuilder.Entity<TblGrade>(entity =>
        {
            entity.HasIndex(g => new { g.StudentId, g.SubjectId }).IsUnique();

            entity.HasOne(g => g.Student)
                .WithMany(s => s.Grades)
                .HasForeignKey(g => g.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(g => g.Subject)
                .WithMany(s => s.Grades)
                .HasForeignKey(g => g.SubjectId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
