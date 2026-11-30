namespace StudentGradeSystem.Database.AppDbContextModels;

public class TblGrade
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int SubjectId { get; set; }
    public decimal Score { get; set; }

    public TblStudent Student { get; set; } = null!;
    public TblSubject Subject { get; set; } = null!;
}
