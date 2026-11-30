namespace StudentGradeSystem.Database.AppDbContextModels;

public class TblStudent
{
    public int Id { get; set; }
    public string StudentNo { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    public List<TblGrade> Grades { get; set; } = [];
}
