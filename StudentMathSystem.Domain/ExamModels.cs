namespace StudentMathSystem.Domain;

/// <summary>
/// Represents a single arithmetic task in an exam, e.g. "2+3/6-4 = 74".
/// </summary>
public class MathTask
{
    public required string Id { get; init; }
    public required string RawExpression { get; init; } // whole "2+3/6-4 = 74" string
    public required string LeftExpression { get; init; } // "2+3/6-4"
    public required decimal StudentResult { get; init; } // parsed numeric part after '='
    public decimal? CorrectResult { get; set; }
    public bool? IsCorrect { get; set; }
}

public class Exam
{
    public required string Id { get; init; }
    public required string TeacherId { get; init; }
    public required string StudentId { get; init; }
    public required DateTime ProcessedAtUtc { get; init; }
    public List<MathTask> Tasks { get; } = [];

    public int TotalTasks => Tasks.Count;
    public int CorrectTasks => Tasks.Count(t => t.IsCorrect == true);
}

/// <summary>
/// Independent abstraction for mathematical expression evaluation.
/// </summary>
public interface IMathExpressionEvaluator
{
    decimal Evaluate(string expression);
}

/// <summary>
/// Abstraction over exam persistence used by application layer and UIs.
/// </summary>
public interface IExamRepository
{
    Task SaveAsync(Exam exam, CancellationToken cancellationToken = default);

    Task<Exam?> GetAsync(string studentId, string examId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Exam>> GetByTeacherAsync(string teacherId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Result DTO returned after processing an uploaded XML document.
/// </summary>
public sealed record ExamProcessingResult(
    string TeacherId,
    IReadOnlyList<Exam> Exams);

