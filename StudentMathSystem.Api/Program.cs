using System.Text;
using Microsoft.AspNetCore.Mvc;
using StudentMathSystem.Application;
using StudentMathSystem.Domain;
using StudentMathSystem.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Core application services
builder.Services.AddStudentMathSystem();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Integration point for third-party applications:
// POST /api/exams/upload-xml
// Accepts an aggregated XML file for multiple students, processes it and returns grading summary.
app.MapPost("/api/exams/upload-xml", async (
        HttpRequest request,
        ExamProcessingService processingService,
        CancellationToken cancellationToken) =>
    {
        using var reader = new StreamReader(request.Body, Encoding.UTF8);
        var xml = await reader.ReadToEndAsync(cancellationToken);
        var result = await processingService.ProcessTeacherXmlAsync(xml, cancellationToken);

        var response = new
        {
            result.TeacherId,
            Exams = result.Exams.Select(e => new
            {
                e.Id,
                e.StudentId,
                e.TeacherId,
                e.ProcessedAtUtc,
                TotalTasks = e.TotalTasks,
                CorrectTasks = e.CorrectTasks
            })
        };

        return Results.Ok(response);
    })
    .Accepts<IFormFile>("application/xml", "text/xml")
    .Produces(StatusCodes.Status200OK)
    .WithName("UploadExamXml")
    .WithDescription("Accepts an XML document containing multiple students' exams and returns grading summary.");

// Read-only analytics endpoint for a single student's exam
app.MapGet("/api/exams/{studentId}/{examId}", async (
        [FromRoute] string studentId,
        [FromRoute] string examId,
        ExamAnalyticsService analyticsService,
        CancellationToken cancellationToken) =>
    {
        var exam = await analyticsService.GetExamAsync(studentId, examId, cancellationToken);
        if (exam is null)
        {
            return Results.NotFound();
        }

        var response = new
        {
            exam.Id,
            exam.StudentId,
            exam.TeacherId,
            exam.ProcessedAtUtc,
            exam.TotalTasks,
            exam.CorrectTasks,
            Tasks = exam.Tasks.Select(t => new
            {
                t.Id,
                t.RawExpression,
                t.LeftExpression,
                t.StudentResult,
                t.CorrectResult,
                t.IsCorrect
            })
        };

        return Results.Ok(response);
    })
    .Produces(StatusCodes.Status200OK)
    .Produces(StatusCodes.Status404NotFound)
    .WithName("GetExamAnalytics")
    .WithDescription("Returns analytical view for a student's exam.");

// Independent math processor integration endpoint
app.MapGet("/api/math/evaluate", (
        [FromQuery] string expression,
        IMathExpressionEvaluator evaluator) =>
    {
        var value = evaluator.Evaluate(expression);
        return Results.Ok(new { Expression = expression, Result = value });
    })
    .Produces(StatusCodes.Status200OK)
    .WithName("EvaluateMathExpression")
    .WithDescription("Evaluates a mathematical expression using the shared math processor.");

app.Run();
