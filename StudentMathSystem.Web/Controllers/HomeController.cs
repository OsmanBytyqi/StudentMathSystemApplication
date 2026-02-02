using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using StudentMathSystem.Application;
using StudentMathSystem.Web.Models;

namespace StudentMathSystem.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ExamProcessingService _processingService;
    private readonly ExamAnalyticsService _analyticsService;

    public HomeController(
        ILogger<HomeController> logger,
        ExamProcessingService processingService,
        ExamAnalyticsService analyticsService)
    {
        _logger = logger;
        _processingService = processingService;
        _analyticsService = analyticsService;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadExamXml(IFormFile xmlFile, CancellationToken cancellationToken)
    {
        if (xmlFile == null || xmlFile.Length == 0)
        {
            ModelState.AddModelError(string.Empty, "Please select a non-empty XML file.");
            return View("Index");
        }

        using var stream = xmlFile.OpenReadStream();
        using var reader = new StreamReader(stream);
        var xml = await reader.ReadToEndAsync(cancellationToken);

        try
        {
            var result = await _processingService.ProcessTeacherXmlAsync(xml, cancellationToken);
            var viewModel = new ExamUploadResultViewModel
            {
                TeacherId = result.TeacherId,
                Exams = result.Exams
                    .Select(e => new ExamSummaryViewModel
                    {
                        ExamId = e.Id,
                        StudentId = e.StudentId,
                        TotalTasks = e.TotalTasks,
                        CorrectTasks = e.CorrectTasks
                    })
                    .ToList()
            };

            return View("UploadResult", viewModel);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to process uploaded exam XML.");
            ModelState.AddModelError(string.Empty, "Failed to process XML. Please check the file format.");
            return View("Index");
        }
    }

    [HttpGet]
    public async Task<IActionResult> StudentExam(string studentId, string examId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(studentId) || string.IsNullOrWhiteSpace(examId))
        {
            return View("StudentExam", null);
        }

        var exam = await _analyticsService.GetExamAsync(studentId, examId, cancellationToken);
        if (exam is null)
        {
            ViewData["NotFound"] = true;
            return View("StudentExam", null);
        }

        var vm = new StudentExamViewModel
        {
            StudentId = exam.StudentId,
            ExamId = exam.Id,
            TeacherId = exam.TeacherId,
            TotalTasks = exam.TotalTasks,
            CorrectTasks = exam.CorrectTasks,
            Tasks = exam.Tasks
                .Select(t => new StudentExamTaskViewModel
                {
                    TaskId = t.Id,
                    RawExpression = t.RawExpression,
                    LeftExpression = t.LeftExpression,
                    StudentResult = t.StudentResult,
                    CorrectResult = t.CorrectResult ?? 0,
                    IsCorrect = t.IsCorrect ?? false
                })
                .ToList()
        };

        return View("StudentExam", vm);
    }
}
