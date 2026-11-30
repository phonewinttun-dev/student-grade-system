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
            new() { StudentNo = "STU-001", Name = "Alice Johnson" },
            new() { StudentNo = "STU-002", Name = "Bob Smith" },
            new() { StudentNo = "STU-003", Name = "Charlie Brown" },
            new() { StudentNo = "STU-004", Name = "Diana Prince" },
            new() { StudentNo = "STU-005", Name = "Ethan Hunt" },
            new() { StudentNo = "STU-006", Name = "Fiona Gallagher" },
            new() { StudentNo = "STU-007", Name = "George Miller" },
            new() { StudentNo = "STU-008", Name = "Hannah Abbott" },
            new() { StudentNo = "STU-009", Name = "Ivan Petrov" },
            new() { StudentNo = "STU-010", Name = "Julia Roberts" }
        ];

        List<TblSubject> subjects =
        [
            new() { Code = "MATH", Name = "Mathematics" },
            new() { Code = "ENG", Name = "English" },
            new() { Code = "SCI", Name = "Science" },
            new() { Code = "HIST", Name = "History" },
            new() { Code = "CS", Name = "Computer Science" }
        ];

        db.Students.AddRange(students);
        db.Subjects.AddRange(subjects);
        db.SaveChanges();

        // Deterministic scores (10 students x 5 subjects), including some < 50 for red highlight in Excel
        decimal[,] scores =
        {
            { 92, 88, 95, 84, 96 }, // Alice   (A)
            { 74, 68, 71, 65, 79 }, // Bob     (B)
            { 42, 55, 48, 60, 52 }, // Charlie (C, with <50 cells)
            { 85, 91, 89, 87, 93 }, // Diana   (A)
            { 38, 44, 41, 49, 46 }, // Ethan   (F, all <50)
            { 66, 72, 69, 75, 70 }, // Fiona   (B)
            { 54, 47, 58, 52, 61 }, // George  (C, one <50)
            { 81, 84, 78, 82, 88 }, // Hannah  (A)
            { 35, 51, 43, 48, 55 }, // Ivan    (F, with <50 cells)
            { 77, 79, 82, 74, 80 }  // Julia   (B)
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
