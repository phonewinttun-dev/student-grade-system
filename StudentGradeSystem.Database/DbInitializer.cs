using StudentGradeSystem.Database.AppDbContextModels;

namespace StudentGradeSystem.Database;

public class DbInitializer
{
    public static void Initialize(AppDbContext db)
    {
        db.Database.EnsureCreated();

        if (db.Students.Any())
        {
            return;
        }

        List<TblStudent> students =
        [
            new() { StudentNo = "STU-001", Name = "Aung Aung" },
            new() { StudentNo = "STU-002", Name = "Kyaw Kyaw" },
            new() { StudentNo = "STU-003", Name = "Hla Hla" },
            new() { StudentNo = "STU-004", Name = "Hsu Hsu" },
            new() { StudentNo = "STU-005", Name = "Min Min" },
            new() { StudentNo = "STU-006", Name = "Su Su" },
            new() { StudentNo = "STU-007", Name = "Zaw Zaw" },
            new() { StudentNo = "STU-008", Name = "Aye Aye" },
            new() { StudentNo = "STU-009", Name = "Thura" },
            new() { StudentNo = "STU-010", Name = "May May" }
        ];

        List<TblSubject> subjects =
        [
            new() { Code = "MYAN", Name = "Myanmar" },
            new() { Code = "ENG", Name = "English" },
            new() { Code = "MATH", Name = "Maths" },
            new() { Code = "SCI", Name = "Science" }
        ];

        db.Students.AddRange(students);
        db.Subjects.AddRange(subjects);
        db.SaveChanges();

        // Deterministic scores (10 students x 4 subjects), including some < 50 for red highlight in Excel
        decimal[,] scores =
        {
            { 92, 88, 95, 84 }, // Aung Aung (A)
            { 74, 68, 71, 65 }, // Kyaw Kyaw (B)
            { 42, 55, 48, 60 }, // Hla Hla   (C, with <50 cells)
            { 85, 91, 89, 87 }, // Hsu Hsu   (A)
            { 38, 44, 41, 49 }, // Min Min   (F, all <50)
            { 66, 72, 69, 75 }, // Su Su     (B)
            { 54, 47, 58, 52 }, // Zaw Zaw   (C, one <50)
            { 81, 84, 78, 82 }, // Aye Aye   (A)
            { 35, 51, 43, 48 }, // Thura     (F, with <50 cells)
            { 77, 79, 82, 74 }  // May May   (B)
        };

        List<TblGrade> grades = [];
        for (int s = 0; s < students.Count; s++)
        {
            for (int sub = 0; sub < subjects.Count; sub++)
            {
                grades.Add(new TblGrade
                {
                    StudentId = students[s].Id,
                    SubjectId = subjects[sub].Id,
                    Score = scores[s, sub]
                });
            }
        }

        db.Grades.AddRange(grades);
        db.SaveChanges();
    }
}
