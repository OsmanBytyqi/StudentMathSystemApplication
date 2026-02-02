using System.Xml.Linq;
using StudentMathSystem.Domain;

namespace StudentMathSystem.Application;

/// <summary>
/// Evaluates arithmetic expressions using a simple shunting-yard parser.
/// Supports +, -, *, / and parentheses with standard precedence.
/// </summary>
public class MathExpressionEvaluator : IMathExpressionEvaluator
{
    public decimal Evaluate(string expression)
    {
        if (string.IsNullOrWhiteSpace(expression))
            throw new ArgumentException("Expression is empty.", nameof(expression));

        var tokens = Tokenize(expression);
        var rpn = ToRpn(tokens);
        return EvaluateRpn(rpn);
    }

    private static IEnumerable<string> Tokenize(string expression)
    {
        var tokens = new List<string>();
        var current = "";

        void FlushCurrent()
        {
            if (current.Length > 0)
            {
                tokens.Add(current);
                current = "";
            }
        }

        foreach (var ch in expression.Replace(" ", string.Empty))
        {
            if (char.IsDigit(ch) || ch == '.')
            {
                current += ch;
            }
            else if ("+-*/()".Contains(ch))
            {
                FlushCurrent();
                tokens.Add(ch.ToString());
            }
            else
            {
                throw new InvalidOperationException($"Unsupported character '{ch}' in expression '{expression}'.");
            }
        }

        FlushCurrent();
        return tokens;
    }

    private static int Precedence(string op) => op switch
    {
        "+" or "-" => 1,
        "*" or "/" => 2,
        _ => 0
    };

    private static bool IsOperator(string token) => token is "+" or "-" or "*" or "/";

    private static Queue<string> ToRpn(IEnumerable<string> tokens)
    {
        var output = new Queue<string>();
        var ops = new Stack<string>();

        foreach (var token in tokens)
        {
            if (decimal.TryParse(token, out _))
            {
                output.Enqueue(token);
            }
            else if (IsOperator(token))
            {
                while (ops.Count > 0 && IsOperator(ops.Peek()) && Precedence(ops.Peek()) >= Precedence(token))
                {
                    output.Enqueue(ops.Pop());
                }
                ops.Push(token);
            }
            else if (token == "(")
            {
                ops.Push(token);
            }
            else if (token == ")")
            {
                while (ops.Count > 0 && ops.Peek() != "(")
                {
                    output.Enqueue(ops.Pop());
                }

                if (ops.Count == 0 || ops.Pop() != "(")
                    throw new InvalidOperationException("Mismatched parentheses in expression.");
            }
        }

        while (ops.Count > 0)
        {
            var op = ops.Pop();
            if (op is "(" or ")")
                throw new InvalidOperationException("Mismatched parentheses in expression.");
            output.Enqueue(op);
        }

        return output;
    }

    private static decimal EvaluateRpn(Queue<string> rpn)
    {
        var stack = new Stack<decimal>();

        while (rpn.Count > 0)
        {
            var token = rpn.Dequeue();
            if (decimal.TryParse(token, out var number))
            {
                stack.Push(number);
            }
            else if (IsOperator(token))
            {
                if (stack.Count < 2)
                    throw new InvalidOperationException("Invalid expression.");

                var b = stack.Pop();
                var a = stack.Pop();
                var result = token switch
                {
                    "+" => a + b,
                    "-" => a - b,
                    "*" => a * b,
                    "/" => b == 0
                        ? throw new DivideByZeroException()
                        : a / b,
                    _ => throw new InvalidOperationException($"Unknown operator '{token}'.")
                };

                stack.Push(result);
            }
            else
            {
                throw new InvalidOperationException($"Unknown token '{token}'.");
            }
        }

        if (stack.Count != 1)
            throw new InvalidOperationException("Invalid expression.");

        return stack.Pop();
    }
}

/// <summary>
/// Application service that accepts teacher XML uploads, parses them,
/// evaluates all tasks and stores the resulting exams.
/// </summary>
public class ExamProcessingService
{
    private readonly IMathExpressionEvaluator _evaluator;
    private readonly IExamRepository _examRepository;

    public ExamProcessingService(IMathExpressionEvaluator evaluator, IExamRepository examRepository)
    {
        _evaluator = evaluator;
        _examRepository = examRepository;
    }

    public async Task<ExamProcessingResult> ProcessTeacherXmlAsync(
        string xmlContent,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(xmlContent))
            throw new ArgumentException("XML content is empty.", nameof(xmlContent));

        var doc = XDocument.Parse(xmlContent);

        var teacherElement = doc.Root
                               ?? throw new InvalidOperationException("Missing root Teacher element.");

        var teacherIdAttr = teacherElement.Attribute("ID") ?? teacherElement.Attribute("Id");
        var teacherId = teacherIdAttr?.Value
                        ?? throw new InvalidOperationException("Teacher ID attribute is required.");

        var exams = new List<Exam>();
        var now = DateTime.UtcNow;

        var studentsElement = teacherElement.Element("Students")
                              ?? teacherElement.Element("students")
                              ?? throw new InvalidOperationException("Missing Students element.");

        foreach (var studentElement in studentsElement.Elements("Student"))
        {
            var studentIdAttr = studentElement.Attribute("ID") ?? studentElement.Attribute("Id");
            var studentId = studentIdAttr?.Value
                            ?? throw new InvalidOperationException("Student ID attribute is required.");

            foreach (var examElement in studentElement.Elements("Exam"))
            {
                var examIdAttr = examElement.Attribute("Id") ?? examElement.Attribute("ID");
                var examId = examIdAttr?.Value
                             ?? throw new InvalidOperationException("Exam Id attribute is required.");

                var exam = new Exam
                {
                    Id = examId,
                    StudentId = studentId,
                    TeacherId = teacherId,
                    ProcessedAtUtc = now
                };

                foreach (var taskElement in examElement.Elements("Task"))
                {
                    var taskIdAttr = taskElement.Attribute("id") ?? taskElement.Attribute("Id") ?? taskElement.Attribute("ID");
                    var taskId = taskIdAttr?.Value ?? Guid.NewGuid().ToString("N");

                    var raw = taskElement.Value.Trim();
                    if (string.IsNullOrWhiteSpace(raw))
                        continue;

                    var parts = raw.Split('=', 2, StringSplitOptions.TrimEntries);
                    if (parts.Length != 2)
                        throw new InvalidOperationException($"Task '{raw}' does not contain '='.");

                    var left = parts[0];
                    if (!decimal.TryParse(parts[1], out var studentResult))
                        throw new InvalidOperationException($"Right side of task '{raw}' is not a valid number.");

                    var correct = _evaluator.Evaluate(left);
                    var isCorrect = correct == studentResult;

                    var task = new MathTask
                    {
                        Id = taskId,
                        RawExpression = raw,
                        LeftExpression = left,
                        StudentResult = studentResult,
                        CorrectResult = correct,
                        IsCorrect = isCorrect
                    };
                    exam.Tasks.Add(task);
                }

                await _examRepository.SaveAsync(exam, cancellationToken);
                exams.Add(exam);
            }
        }

        return new ExamProcessingResult(teacherId, exams);
    }
}

/// <summary>
/// Application service for read-only analytical views.
/// </summary>
public class ExamAnalyticsService
{
    private readonly IExamRepository _examRepository;

    public ExamAnalyticsService(IExamRepository examRepository)
    {
        _examRepository = examRepository;
    }

    public async Task<Exam?> GetExamAsync(string studentId, string examId, CancellationToken cancellationToken = default)
        => await _examRepository.GetAsync(studentId, examId, cancellationToken);

    public async Task<IReadOnlyList<Exam>> GetExamsByTeacherAsync(string teacherId, CancellationToken cancellationToken = default)
        => await _examRepository.GetByTeacherAsync(teacherId, cancellationToken);
}

