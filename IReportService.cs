using CollegeManagementSystem.Models;

namespace CollegeManagementSystem.Services
{
    public interface IReportService
    {
        byte[] GenerateStudentDirectoryPdf(List<Student> students);
        byte[] GenerateFeeCollectionReportPdf(List<FeeRecord> fees);
        byte[] GenerateAttendanceReportPdf(List<AttendanceSummaryViewModel> attendanceSummary);
    }

    public class AttendanceSummaryViewModel
    {
        public string StudentName { get; set; } = string.Empty;
        public string RegisterNumber { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Course { get; set; } = string.Empty;
        public int TotalWorkingDays { get; set; }
        public int DaysPresent { get; set; }
        public int DaysAbsent { get; set; }
        public double AttendancePercentage { get; set; }
    }
}
