namespace StudentGradeSystem.Domain.Features.Report;

public static class GradeCalculator
{
    public static decimal CalculateAverage(IReadOnlyCollection<decimal> scores)
    {
        if (scores.Count == 0)
            return 0m;

        return Math.Round(scores.Average(), 2);
    }

    public static string GetLetterGrade(decimal average) => average switch
    {
        >= 80m => "A",
        >= 65m => "B",
        >= 50m => "C",
        _ => "F"
    };
}
