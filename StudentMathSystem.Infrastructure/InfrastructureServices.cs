using System.Collections.Concurrent;
using Microsoft.Extensions.DependencyInjection;
using StudentMathSystem.Application;
using StudentMathSystem.Domain;

namespace StudentMathSystem.Infrastructure;

/// <summary>
/// Simple in-memory repository implementation suitable for demo and testing.
/// </summary>
public class InMemoryExamRepository : IExamRepository
{
    private readonly ConcurrentDictionary<(string StudentId, string ExamId), Exam> _byStudentExam = new();
    private readonly ConcurrentDictionary<string, List<Exam>> _byTeacher = new();

    public Task SaveAsync(Exam exam, CancellationToken cancellationToken = default)
    {
        _byStudentExam[(exam.StudentId, exam.Id)] = exam;

        var list = _byTeacher.GetOrAdd(exam.TeacherId, _ => []);
        lock (list)
        {
            var existingIndex = list.FindIndex(e => e.StudentId == exam.StudentId && e.Id == exam.Id);
            if (existingIndex >= 0)
            {
                list[existingIndex] = exam;
            }
            else
            {
                list.Add(exam);
            }
        }

        return Task.CompletedTask;
    }

    public Task<Exam?> GetAsync(string studentId, string examId, CancellationToken cancellationToken = default)
    {
        _byStudentExam.TryGetValue((studentId, examId), out var exam);
        return Task.FromResult<Exam?>(exam);
    }

    public Task<IReadOnlyList<Exam>> GetByTeacherAsync(string teacherId, CancellationToken cancellationToken = default)
    {
        if (_byTeacher.TryGetValue(teacherId, out var list))
        {
            lock (list)
            {
                return Task.FromResult<IReadOnlyList<Exam>>(list.ToList());
            }
        }

        return Task.FromResult<IReadOnlyList<Exam>>(Array.Empty<Exam>());
    }
}

/// <summary>
/// DI registration helpers for API and Web projects.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddStudentMathSystem(this IServiceCollection services)
    {
        services.AddSingleton<IExamRepository, InMemoryExamRepository>();
        services.AddSingleton<IMathExpressionEvaluator, MathExpressionEvaluator>();
        services.AddScoped<ExamProcessingService>();
        services.AddScoped<ExamAnalyticsService>();
        return services;
    }
}

