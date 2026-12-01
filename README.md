# Student Grade System (ClosedXML Excel Export)

A practice ASP.NET Core (.NET 10) Web API project demonstrating how to generate formatted, multi-sheet Excel (`.xlsx`) reports using **ClosedXML**, backed by **EF Core + SQLite** with automatic database creation and seeding.

## Features
- **Self-creating & self-seeding SQLite database** (`EnsureCreated` + 10 students × 4 subjects seeded automatically on startup).
- **CRUD API** for `Student`, `Subject`, and `Grade` using a shared `Result<T>` pattern.
- **Two-sheet Excel Grade Report** (`GET /api/report/grades`):
  - **Sheet 1 (`Grade Report`)**: Merged title, styled & frozen header row, per-student scores, Total, Average (`0.00`), Letter grade (`A ≥ 80`, `B ≥ 65`, `C ≥ 50`, else `F`), conditional red highlighting for scores `< 50`, thin borders, and auto-fitted columns.
  - **Sheet 2 (`Subject Summary`)**: Dynamic cross-sheet Excel formulas (`AVERAGE`, `MAX`, `MIN`) referencing Sheet 1.

## Project Structure
- `StudentGradeSystem.Api` — Controllers, `Program.cs`, Scalar API reference, and `.http` test file.
- `StudentGradeSystem.Domain` — Business services, validation policies, ClosedXML exporter, and DI registration (`FeatureManager.AddDomain`).
- `StudentGradeSystem.Database` — EF Core entities (`TblStudent`, `TblSubject`, `TblGrade`), `AppDbContext`, and `DbInitializer`.
- `StudentGradeSystem.Shared` — Shared `Result` / `Result<T>` response wrapper.

## How the Report Service Works

```mermaid
flowchart TD
    A["GET /api/report/grades"] --> B["ReportController"]
    B --> C["GradeReportService"]
    C --> D["Query SQLite via AppDbContext<br/>(Students, Subjects, Grades)"]
    D --> E["Pivot scores & compute<br/>Total, Average, Letter<br/>(GradeCalculator)"]
    E --> F["IGradeReportExporter<br/>(ExcelGradeReportExporter)"]
    F --> G["ClosedXML builds 2 sheets:<br/>• Grade Report (styles + red < 50)<br/>• Subject Summary (formulas)"]
    G --> H["Save to MemoryStream → byte[]"]
    H --> I["Return .xlsx File Download"]
```

## Running & Testing Locally

1. **Run the API:**
   ```powershell
   dotnet run --project StudentGradeSystem.Api
   ```
   On first run, `studentgrade.db` is created and seeded automatically.

2. **Test in Scalar UI:**
   Open `/scalar/v1` in your browser (e.g. `https://localhost:7281/scalar/v1` or `http://localhost:5134/scalar/v1`), send `GET /api/Report/grades`, and click **Download** to save the `.xlsx` file.

   ![Testing GET /api/Report/grades in Scalar UI](docs/images/scalar-report-download.jpg)

3. **View the `.xlsx` Report in Excel:**

   **Sheet 1 — Grade Report** (scores `< 50` highlighted in red):
   ![Grade Report sheet in Excel](docs/images/excel-grade-report.jpg)

   **Sheet 2 — Subject Summary** (live `AVERAGE`, `MAX`, `MIN` formulas referencing Sheet 1):
   ![Subject Summary sheet in Excel](docs/images/excel-subject-summary.jpg)
