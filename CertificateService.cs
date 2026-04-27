using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using CollegeManagementSystem.Models;

namespace CollegeManagementSystem.Services
{
    public interface ICertificateService
    {
        byte[] GenerateCertificate(Student student, string documentType, string reason, List<Result>? academicResults = null, double? attendancePercentage = null);
    }

    public class CertificateService : ICertificateService
    {
        public byte[] GenerateCertificate(Student student, string documentType, string reason, List<Result>? academicResults = null, double? attendancePercentage = null)
        {
            try
            {
                var pdf = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(1, Unit.Inch);
                        page.PageColor(Colors.White);
                        
                        // Using default fonts to avoid issues with missing font families
                        page.DefaultTextStyle(x => x.FontSize(12));

                        page.Content().Border(1).Padding(20).Column(column =>
                        {
                            // Header
                            column.Item().AlignCenter().Text("JAMAL MOHAMED COLLEGE")
                                .FontSize(24).Bold().FontColor(Colors.Blue.Medium);
                            
                            column.Item().AlignCenter().Text("(Autonomous)")
                                .FontSize(12).SemiBold();
                            
                            column.Item().AlignCenter().Text("College with Potential for Excellence")
                                .FontSize(10).Italic();
                            
                            column.Item().AlignCenter().Text("Accredited with 'A++' Grade by NAAC (4th Cycle) | ISO 9001:2015 Certified")
                                .FontSize(10);

                            column.Item().PaddingVertical(5).LineHorizontal(1);

                            // Title
                            column.Item().PaddingTop(10).AlignCenter().Text(documentType.ToUpper())
                                .FontSize(18).Bold().Underline();

                            // Student Info
                            column.Item().PaddingTop(20).Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn();
                                    columns.RelativeColumn();
                                });

                                table.Cell().Text(t => { t.Span("Name: ").Bold(); t.Span($"{student.FirstName} {student.LastName}"); });
                                table.Cell().Text(t => { t.Span("Register No: ").Bold(); t.Span(student.AdmissionNumber); });
                                table.Cell().Text(t => { t.Span("Course & Dept: ").Bold(); t.Span(student.Department?.Name ?? "N/A"); });
                                table.Cell().Text(t => { t.Span("Sem: ").Bold(); t.Span(student.CurrentSemester.ToString()); });
                                table.Cell().Text(t => { t.Span("Acd. Year: ").Bold(); t.Span($"{DateTime.Now.Year} - {DateTime.Now.Year + 1}"); });
                                
                                if (attendancePercentage.HasValue)
                                {
                                    table.Cell().Text(t => { t.Span("Attd. %: ").Bold(); t.Span($"{attendancePercentage.Value:F1}%"); });
                                }
                                
                                table.Cell().Text(t => { t.Span("Place: ").Bold(); t.Span("Trichy"); });
                            });

                            // Results Table
                            if ((documentType.Contains("Transcript") || documentType.Contains("Performance Report")) && academicResults != null && academicResults.Any())
                            {
                                column.Item().PaddingTop(20).Text("ACADEMIC PERFORMANCE").Bold().Underline().AlignCenter();

                                column.Item().PaddingTop(10).Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.ConstantColumn(40);
                                        columns.RelativeColumn(3);
                                        columns.RelativeColumn();
                                        columns.RelativeColumn();
                                        columns.RelativeColumn();
                                    });

                                    table.Header(header =>
                                    {
                                        header.Cell().BorderBottom(1).PaddingVertical(5).AlignCenter().Text("S.No").Bold();
                                        header.Cell().BorderBottom(1).PaddingVertical(5).AlignCenter().Text("Subject Name").Bold();
                                        header.Cell().BorderBottom(1).PaddingVertical(5).AlignCenter().Text("Max").Bold();
                                        header.Cell().BorderBottom(1).PaddingVertical(5).AlignCenter().Text("Obt.").Bold();
                                        header.Cell().BorderBottom(1).PaddingVertical(5).AlignCenter().Text("Grade").Bold();
                                    });

                                    int sn = 1;
                                    double totalObtained = 0;
                                    double totalMax = 0;

                                    foreach (var res in academicResults)
                                    {
                                        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).PaddingVertical(3).AlignCenter().Text(sn++.ToString());
                                        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).PaddingVertical(3).AlignLeft().Text(res.Exam.Name);
                                        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).PaddingVertical(3).AlignCenter().Text(res.Exam.MaxMarks.ToString());
                                        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).PaddingVertical(3).AlignCenter().Text(res.MarksObtained.ToString());
                                        
                                        double prc = (res.MarksObtained / res.Exam.MaxMarks) * 100;
                                        string grd = prc >= 90 ? "O" : prc >= 80 ? "A+" : prc >= 70 ? "A" : prc >= 60 ? "B+" : prc >= 50 ? "B" : "F";
                                        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).PaddingVertical(3).AlignCenter().Text(grd).Bold();

                                        totalObtained += res.MarksObtained;
                                        totalMax += res.Exam.MaxMarks;
                                    }

                                    if (totalMax > 0)
                                    {
                                        double perc = (totalObtained / totalMax) * 100;
                                        double cgpa = perc / 10;

                                        column.Item().PaddingTop(15).Row(row =>
                                        {
                                            row.RelativeItem().Text(t => { t.Span("CGPA: ").Bold(); t.Span(cgpa.ToString("F2")); });
                                            row.RelativeItem().AlignRight().Text(t => { t.Span("Result: ").Bold(); t.Span(cgpa >= 5 ? "PASS" : "FAIL").FontColor(cgpa >= 5 ? Colors.Green.Medium : Colors.Red.Medium); });
                                        });
                                    }
                                });
                            }

                            if (documentType.Contains("Transcript"))
                            {
                                column.Item().PaddingTop(20).Text(text =>
                                {
                                    text.Span("Official Declaration: ").Bold().Underline();
                                    text.Span(" This document serves as a complete academic record of the student issued by Jamal Mohamed College.");
                                });
                            }

                            // Issuance Reason
                            column.Item().PaddingTop(20).Text(text =>
                            {
                                text.Span("Purpose: ").Bold();
                                text.Span(reason).Italic();
                            });

                            // Footer
                            column.Item().PaddingTop(60).Row(row =>
                            {
                                row.RelativeItem().Column(c =>
                                {
                                    c.Item().Text($"Date: {DateTime.Now:MMMM dd, yyyy}");
                                    c.Item().Text($"Place: Trichy");
                                });

                                row.RelativeItem().Column(c =>
                                {
                                    c.Item().AlignRight().Text("___________________________");
                                    c.Item().AlignRight().Text("Principal").Bold();
                                });
                            });
                        });
                    });
                });

                return pdf.GeneratePdf();
            }
            catch (Exception ex)
            {
                // Rethrow to be caught by the PageModel
                throw new Exception("PDF Generation Error: " + ex.Message, ex);
            }
        }
    }
}
