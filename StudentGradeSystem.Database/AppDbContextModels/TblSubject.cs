namespace StudentGradeSystem.Database.AppDbContextModels;

public class TblSubject
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    public List<TblGrade> Grades { get; set; } = [];
}
