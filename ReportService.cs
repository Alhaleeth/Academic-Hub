using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using CollegeManagementSystem.Models;

namespace CollegeManagementSystem.Services
{
    public class ReportService : IReportService
    {
        private void ComposeHeader(IContainer container, string title)
        {
            container.Column(column =>
            {
                column.Item().AlignCenter().Text("JAMAL MOHAMED COLLEGE")
                    .FontSize(24).Bold().FontColor(Colors.Blue.Medium);
                
                column.Item().AlignCenter().Text("(Autonomous)")
                    .FontSize(12).SemiBold();
                
                column.Item().AlignCenter().Text("Trichy, Tamil Nadu")
                    .FontSize(11).Bold();
                
                column.Item().PaddingVertical(5).LineHorizontal(1);
                
                column.Item().PaddingTop(10).AlignCenter().Text(title.ToUpper())
                    .FontSize(18).Bold().Underline();
                
                column.Item().AlignRight().Text($"Generated Date: {DateTime.Now:dd/MM/yyyy HH:mm}")
                    .FontSize(10).Italic();
            });
        }

        public byte[] GenerateStudentDirectoryPdf(List<Student> students)
        {
            var pdf = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(0.5f, Unit.Inch);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(9));

                    page.Header().Element(c => ComposeHeader(c, "Student Directory Report"));

                    page.Content().PaddingTop(10).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(25); // S.No
                            columns.RelativeColumn(2);  // Name
                            columns.RelativeColumn(1.5f); // Register
                            columns.RelativeColumn(1.5f); // Dept
                            columns.RelativeColumn(1);  // Sem
                            columns.RelativeColumn(1);  // Gender
                            columns.RelativeColumn(1.2f); // DOB
                            columns.RelativeColumn(1.5f); // Mobile
                            columns.RelativeColumn(2);  // Email
                            columns.RelativeColumn(1.2f); // Admission Date
                            columns.ConstantColumn(40); // Status
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(CellStyle).Text("S.No");
                            header.Cell().Element(CellStyle).Text("Student Name");
                            header.Cell().Element(CellStyle).Text("Reg. No");
                            header.Cell().Element(CellStyle).Text("Department");
                            header.Cell().Element(CellStyle).Text("Sem");
                            header.Cell().Element(CellStyle).Text("Gen");
                            header.Cell().Element(CellStyle).Text("D.O.B");
                            header.Cell().Element(CellStyle).Text("Mobile");
                            header.Cell().Element(CellStyle).Text("Email");
                            header.Cell().Element(CellStyle).Text("Adm. Date");
                            header.Cell().Element(CellStyle).Text("Status");

                            static IContainer CellStyle(IContainer container) => container.DefaultTextStyle(x => x.Bold()).PaddingVertical(5).BorderBottom(1).AlignCenter();
                        });

                        int sn = 1;
                        foreach (var s in students)
                        {
                            table.Cell().Element(RowStyle).Text(sn++.ToString());
                            table.Cell().Element(RowStyle).Text($"{s.FirstName} {s.LastName}");
                            table.Cell().Element(RowStyle).Text(s.AdmissionNumber);
                            table.Cell().Element(RowStyle).Text(s.Department?.Name ?? "N/A");
                            table.Cell().Element(RowStyle).Text(s.CurrentSemester.ToString());
                            table.Cell().Element(RowStyle).Text(s.Gender);
                            table.Cell().Element(RowStyle).Text(s.DateOfBirth.ToString("dd/MM/yyyy"));
                            table.Cell().Element(RowStyle).Text(s.PhoneNumber);
                            table.Cell().Element(RowStyle).Text(s.Email);
                            table.Cell().Element(RowStyle).Text(s.AdmissionDate.ToString("dd/MM/yyyy"));
                            table.Cell().Element(RowStyle).Text(s.IsActive ? "Active" : "Inactive");

                            static IContainer RowStyle(IContainer container) => container.BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).PaddingVertical(3).AlignCenter();
                        }
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Page ");
                        x.CurrentPageNumber();
                        x.Span(" of ");
                        x.TotalPages();
                    });
                });
            });

            return pdf.GeneratePdf();
        }

        public byte[] GenerateFeeCollectionReportPdf(List<FeeRecord> fees)
        {
            var pdf = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(0.5f, Unit.Inch);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(9));

                    page.Header().Element(c => ComposeHeader(c, "Fee Collection Report"));

                    page.Content().PaddingTop(10).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(25);
                            columns.RelativeColumn(2);  // Name
                            columns.RelativeColumn(1.5f); // Register
                            columns.RelativeColumn(1.5f); // Dept
                            columns.RelativeColumn(1.2f); // Total
                            columns.RelativeColumn(1.2f); // Paid
                            columns.RelativeColumn(1.2f); // Due
                            columns.RelativeColumn(1.5f); // Date
                            columns.RelativeColumn(1.2f); // Mode
                            columns.RelativeColumn(1.5f); // Trans ID
                            columns.RelativeColumn(1);  // Status
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(CellStyle).Text("S.No");
                            header.Cell().Element(CellStyle).Text("Student Name");
                            header.Cell().Element(CellStyle).Text("Reg. No");
                            header.Cell().Element(CellStyle).Text("Department");
                            header.Cell().Element(CellStyle).Text("Total");
                            header.Cell().Element(CellStyle).Text("Paid");
                            header.Cell().Element(CellStyle).Text("Due");
                            header.Cell().Element(CellStyle).Text("Pay Date");
                            header.Cell().Element(CellStyle).Text("Mode");
                            header.Cell().Element(CellStyle).Text("Trx ID");
                            header.Cell().Element(CellStyle).Text("Status");

                            static IContainer CellStyle(IContainer container) => container.DefaultTextStyle(x => x.Bold()).PaddingVertical(5).BorderBottom(1).AlignCenter();
                        });

                        int sn = 1;
                        foreach (var f in fees)
                        {
                            decimal total = f.Amount;
                            decimal paid = f.Status == "Paid" ? f.Amount : 0;
                            decimal due = total - paid;

                            table.Cell().Element(RowStyle).Text(sn++.ToString());
                            table.Cell().Element(RowStyle).AlignLeft().Text($"{f.Student.FirstName} {f.Student.LastName}");
                            table.Cell().Element(RowStyle).Text(f.Student.AdmissionNumber);
                            table.Cell().Element(RowStyle).Text(f.Student.Department?.Name ?? "N/A");
                            table.Cell().Element(RowStyle).Text(total.ToString("N2"));
                            table.Cell().Element(RowStyle).Text(paid.ToString("N2"));
                            table.Cell().Element(RowStyle).Text(due.ToString("N2"));
                            table.Cell().Element(RowStyle).Text(f.PaymentDate?.ToString("dd/MM/yyyy") ?? "-");
                            table.Cell().Element(RowStyle).Text("Online"); // Defaulting since field missing in basic model
                            table.Cell().Element(RowStyle).Text(f.TransactionId ?? "-");
                            table.Cell().Element(RowStyle).Text(f.Status);

                            static IContainer RowStyle(IContainer container) => container.BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).PaddingVertical(3).AlignCenter();
                        }
                    });
                });
            });

            return pdf.GeneratePdf();
        }

        public byte[] GenerateAttendanceReportPdf(List<AttendanceSummaryViewModel> attendanceSummary)
        {
            var pdf = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(0.5f, Unit.Inch);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Element(c => ComposeHeader(c, "Attendance Summary Report"));

                    page.Content().PaddingTop(10).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(30);
                            columns.RelativeColumn(2.5f); // Name
                            columns.RelativeColumn(1.5f); // Reg
                            columns.RelativeColumn(1);    // TWD
                            columns.RelativeColumn(1);    // Pres
                            columns.RelativeColumn(1);    // Abs
                            columns.RelativeColumn(1);    // %
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(CellStyle).Text("S.No");
                            header.Cell().Element(CellStyle).Text("Student Name");
                            header.Cell().Element(CellStyle).Text("Reg. No");
                            header.Cell().Element(CellStyle).Text("T.W.D");
                            header.Cell().Element(CellStyle).Text("Pres.");
                            header.Cell().Element(CellStyle).Text("Abs.");
                            header.Cell().Element(CellStyle).Text("%");

                            static IContainer CellStyle(IContainer container) => container.DefaultTextStyle(x => x.Bold()).PaddingVertical(5).BorderBottom(1).AlignCenter();
                        });

                        int sn = 1;
                        foreach (var item in attendanceSummary)
                        {
                            table.Cell().Element(RowStyle).Text(sn++.ToString());
                            table.Cell().Element(RowStyle).AlignLeft().Text(item.StudentName);
                            table.Cell().Element(RowStyle).Text(item.RegisterNumber);
                            table.Cell().Element(RowStyle).Text(item.TotalWorkingDays.ToString());
                            table.Cell().Element(RowStyle).Text(item.DaysPresent.ToString());
                            table.Cell().Element(RowStyle).Text(item.DaysAbsent.ToString());
                            table.Cell().Element(RowStyle).Text($"{item.AttendancePercentage:F1}%");

                            static IContainer RowStyle(IContainer container) => container.BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).PaddingVertical(3).AlignCenter();
                        }
                    });
                });
            });

            return pdf.GeneratePdf();
        }
    }
}
