namespace StudentMathSystem.Web.Models;

public class StudentExamViewModel
{
    public string StudentId { get; set; } = string.Empty;
    public string ExamId { get; set; } = string.Empty;
    public string TeacherId { get; set; } = string.Empty;

    public int TotalTasks { get; set; }
    public int CorrectTasks { get; set; }

    public List<StudentExamTaskViewModel> Tasks { get; set; } = [];
}

public class StudentExamTaskViewModel
{
    public string TaskId { get; set; } = string.Empty;
    public string RawExpression { get; set; } = string.Empty;
    public string LeftExpression { get; set; } = string.Empty;
    public decimal StudentResult { get; set; }
    public decimal CorrectResult { get; set; }
    public bool IsCorrect { get; set; }
}

