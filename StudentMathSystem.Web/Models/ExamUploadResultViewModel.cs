namespace StudentMathSystem.Web.Models;

public class ExamUploadResultViewModel
{
    public string TeacherId { get; set; } = string.Empty;
    public List<ExamSummaryViewModel> Exams { get; set; } = [];
}

public class ExamSummaryViewModel
{
    public string ExamId { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public int TotalTasks { get; set; }
    public int CorrectTasks { get; set; }
}

