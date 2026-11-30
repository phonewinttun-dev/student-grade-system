using ClosedXML.Excel;

namespace StudentGradeSystem.Domain.Features.Report;

public class ExcelGradeReportExporter : IGradeReportExporter
{
    private const string GradeReportSheetName = "Grade Report";
    private const string SubjectSummarySheetName = "Subject Summary";

    public byte[] Export(IReadOnlyList<string> subjectNames, IReadOnlyList<StudentGradeRow> rows)
    {
        using var workbook = new XLWorkbook();

        BuildGradeReportSheet(workbook, subjectNames, rows);
        BuildSubjectSummarySheet(workbook, subjectNames, rows.Count);

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    private static void BuildGradeReportSheet(
        XLWorkbook workbook,
        IReadOnlyList<string> subjectNames,
        IReadOnlyList<StudentGradeRow> rows)
    {
        var ws = workbook.Worksheets.Add(GradeReportSheetName);

        // Columns: 1=Student No, 2=Name, 3..(2+N)=Subjects, then Total, Average, Letter
        int firstSubjectCol = 3;
        int lastSubjectCol = firstSubjectCol + subjectNames.Count - 1;
        int totalCol = lastSubjectCol + 1;
        int averageCol = lastSubjectCol + 2;
        int letterCol = lastSubjectCol + 3;

        // Row 1: Title
        var titleRange = ws.Range(1, 1, 1, letterCol);
        titleRange.Merge();
        titleRange.Value = "Student Grade Report";
        titleRange.Style.Font.Bold = true;
        titleRange.Style.Font.FontSize = 14;
        titleRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        // Row 2: Headers
        ws.Cell(2, 1).Value = "Student No";
        ws.Cell(2, 2).Value = "Student Name";

        for (int i = 0; i < subjectNames.Count; i++)
        {
            ws.Cell(2, firstSubjectCol + i).Value = subjectNames[i];
        }

        ws.Cell(2, totalCol).Value = "Total";
        ws.Cell(2, averageCol).Value = "Average";
        ws.Cell(2, letterCol).Value = "Letter";

        var headerRange = ws.Range(2, 1, 2, letterCol);
        StyleHeader(headerRange);

        // Freeze title + header rows so they stay visible when scrolling
        ws.SheetView.FreezeRows(2);

        // Rows 3..N: Student data
        int dataStartRow = 3;
        for (int r = 0; r < rows.Count; r++)
        {
            int currentRow = dataStartRow + r;
            var student = rows[r];

            ws.Cell(currentRow, 1).Value = student.StudentNo;
            ws.Cell(currentRow, 2).Value = student.Name;

            for (int c = 0; c < subjectNames.Count; c++)
            {
                var subjectName = subjectNames[c];
                if (student.SubjectScores.TryGetValue(subjectName, out var score) && score.HasValue)
                {
                    ws.Cell(currentRow, firstSubjectCol + c).Value = score.Value;
                }
            }

            ws.Cell(currentRow, totalCol).Value = student.Total;
            ws.Cell(currentRow, averageCol).Value = student.Average;
            ws.Cell(currentRow, averageCol).Style.NumberFormat.Format = "0.00";

            var letterCell = ws.Cell(currentRow, letterCol);
            letterCell.Value = student.Letter;
            letterCell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        }

        int dataEndRow = dataStartRow + rows.Count - 1;

        // Highlight failing scores (< 50) in light red with dark red text
        var scoresRange = ws.Range(dataStartRow, firstSubjectCol, dataEndRow, lastSubjectCol);
        scoresRange.AddConditionalFormat()
            .WhenLessThan(50)
            .Fill.SetBackgroundColor(XLColor.FromHtml("#FFC7CE"))
            .Font.SetFontColor(XLColor.FromHtml("#9C0006"));

        // Add thin borders around the whole table (headers + data)
        var tableRange = ws.Range(2, 1, dataEndRow, letterCol);
        tableRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        tableRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

        ws.Columns().AdjustToContents();
    }

    private static void BuildSubjectSummarySheet(
        XLWorkbook workbook,
        IReadOnlyList<string> subjectNames,
        int studentCount)
    {
        var ws = workbook.Worksheets.Add(SubjectSummarySheetName);

        // Row 1: Title
        var titleRange = ws.Range(1, 1, 1, 4);
        titleRange.Merge();
        titleRange.Value = "Subject Summary";
        titleRange.Style.Font.Bold = true;
        titleRange.Style.Font.FontSize = 14;
        titleRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        // Row 2: Headers
        ws.Cell(2, 1).Value = "Subject";
        ws.Cell(2, 2).Value = "Average";
        ws.Cell(2, 3).Value = "Highest";
        ws.Cell(2, 4).Value = "Lowest";

        StyleHeader(ws.Range(2, 1, 2, 4));
        ws.SheetView.FreezeRows(2);

        // Rows 3..N: Formulas referencing Sheet 1 ("Grade Report")
        int firstSubjectColOnSheet1 = 3;
        int sheet1StartRow = 3;
        int sheet1EndRow = sheet1StartRow + studentCount - 1;

        for (int i = 0; i < subjectNames.Count; i++)
        {
            int currentRow = 3 + i;
            string colLetter = XLHelper.GetColumnLetterFromNumber(firstSubjectColOnSheet1 + i);
            string scoreRef = $"'{GradeReportSheetName}'!{colLetter}{sheet1StartRow}:{colLetter}{sheet1EndRow}";

            ws.Cell(currentRow, 1).Value = subjectNames[i];

            ws.Cell(currentRow, 2).FormulaA1 = $"AVERAGE({scoreRef})";
            ws.Cell(currentRow, 2).Style.NumberFormat.Format = "0.00";

            ws.Cell(currentRow, 3).FormulaA1 = $"MAX({scoreRef})";
            ws.Cell(currentRow, 4).FormulaA1 = $"MIN({scoreRef})";
        }

        int lastRow = 2 + subjectNames.Count;
        var tableRange = ws.Range(2, 1, lastRow, 4);
        tableRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        tableRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

        ws.Columns().AdjustToContents();
    }

    private static void StyleHeader(IXLRange headerRange)
    {
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Font.FontColor = XLColor.White;
        headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#1F4E78");
        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
    }
}
