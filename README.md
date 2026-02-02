# Student Math System

A comprehensive .NET application for processing and grading student math exams from XML files. The system automatically evaluates arithmetic expressions, compares them with student answers, and provides detailed analytics for both teachers and students.

## Overview

The Student Math System is designed to streamline the exam grading process for mathematics teachers. Teachers can upload XML files containing multiple students' exam data, and the system will:

- Parse and validate the XML structure
- Evaluate arithmetic expressions using a custom expression evaluator
- Compare student answers with correct results
- Store exam results for later retrieval
- Provide analytics and detailed feedback

## Features

- **XML Exam Processing**: Upload and process aggregated XML files containing multiple students' exams
- **Arithmetic Expression Evaluation**: Supports `+`, `-`, `*`, `/` operations with parentheses and proper operator precedence
- **Automatic Grading**: Compares student answers with computed correct results
- **Web Interface**: User-friendly MVC web application for teachers and students
- **REST API**: Programmatic access for third-party integrations
- **Exam Analytics**: View detailed exam results with task-by-task breakdown
- **In-Memory Storage**: Fast, lightweight storage suitable for demos and testing

## Architecture

The application follows **Clean Architecture** principles with clear separation of concerns:

```
StudentMathSystem/
├── StudentMathSystem.Domain/          # Core domain models and interfaces
│   └── ExamModels.cs                  # Exam, MathTask, IExamRepository, IMathExpressionEvaluator
│
├── StudentMathSystem.Application/     # Business logic and application services
│   └── ExamServices.cs                # ExamProcessingService, ExamAnalyticsService, MathExpressionEvaluator
│
├── StudentMathSystem.Infrastructure/  # Infrastructure implementations
│   └── InfrastructureServices.cs      # InMemoryExamRepository, DependencyInjection setup
│
├── StudentMathSystem.Web/             # MVC Web Application (UI)
│   ├── Controllers/                   # HomeController with upload and view actions
│   ├── Views/                         # Razor views for UI
│   └── Models/                        # View models
│
├── StudentMathSystem.Api/             # REST API (Programmatic access)
│   └── Program.cs                     # API endpoints for XML upload and exam retrieval
│
└── StudentMathSystem.Tests/           # Unit tests
```

### Layer Responsibilities

- **Domain**: Contains core business entities (`Exam`, `MathTask`) and abstractions (`IExamRepository`, `IMathExpressionEvaluator`)
- **Application**: Implements business logic including XML parsing, expression evaluation (using Shunting Yard algorithm), and exam processing
- **Infrastructure**: Provides concrete implementations (in-memory repository) and dependency injection configuration
- **Web**: MVC web interface for human interaction
- **Api**: RESTful API endpoints for programmatic access

### Expression Evaluation

The system uses a **Shunting Yard algorithm** to convert infix notation to Reverse Polish Notation (RPN), then evaluates the RPN expression. This ensures proper operator precedence and supports parentheses.

## Prerequisites

- **.NET 9.0 SDK** or later
- A code editor or IDE (Visual Studio, VS Code, Rider, etc.)

## How to Run

### Option 1: Run the Web Application (Recommended for UI)

1. Navigate to the Web project directory:
   ```bash
   cd StudentMathSystem.Web
   ```

2. Run the application:
   ```bash
   dotnet run
   ```

3. Open your browser and navigate to the URL shown in the console 

4. The web interface provides:
   - **Teacher Section**: Upload XML exam files
   - **Student Section**: View exam analytics by entering Student ID and Exam ID

### Option 2: Run the API Project

1. Navigate to the API project directory:
   ```bash
   cd StudentMathSystem.Api
   ```

2. Run the application:
   ```bash
   dotnet run
   ```

3. The API will be available at the URL shown in the console. In development mode, OpenAPI documentation is available at `/openapi/v1.json`

### Option 3: Run from Solution Root

You can also run from the solution root by specifying the project:

```bash
dotnet run --project StudentMathSystem.Web
# or
dotnet run --project StudentMathSystem.Api
```

## XML Format

The system expects XML files in the following format:

```xml
<Teacher ID="teacher123">
  <Students>
    <Student ID="student001">
      <Exam Id="exam001">
        <Task id="task1">2 + 3 = 5</Task>
        <Task id="task2">10 / 2 = 5</Task>
        <Task id="task3">(2 + 3) * 4 = 20</Task>
      </Exam>
    </Student>
    <Student ID="student002">
      <Exam Id="exam001">
        <Task id="task1">2 + 3 = 6</Task>
        <Task id="task2">10 / 2 = 5</Task>
      </Exam>
    </Student>
  </Students>
</Teacher>
```

### XML Structure Requirements

- **Root Element**: `<Teacher>` with `ID` or `Id` attribute
- **Students Container**: `<Students>` or `<students>` element
- **Student Elements**: `<Student>` with `ID` or `Id` attribute
- **Exam Elements**: `<Exam>` with `Id` or `ID` attribute
- **Task Elements**: `<Task>` with `id`, `Id`, or `ID` attribute (optional, auto-generated if missing)
- **Task Content**: Format `"expression = studentAnswer"` where:
  - `expression` is a valid arithmetic expression (supports `+`, `-`, `*`, `/`, parentheses)
  - `studentAnswer` is a numeric value

## API Endpoints

### POST `/api/exams/upload-xml`

Uploads and processes an XML exam file.

**Request**: 
- Content-Type: `application/xml` or `text/xml`
- Body: XML content as string

**Response**:
```json
{
  "teacherId": "teacher123",
  "exams": [
    {
      "id": "exam001",
      "studentId": "student001",
      "teacherId": "teacher123",
      "processedAtUtc": "2024-01-01T12:00:00Z",
      "totalTasks": 3,
      "correctTasks": 2
    }
  ]
}
```

### GET `/api/exams/{studentId}/{examId}`

Retrieves detailed exam analytics for a specific student's exam.

**Response**:
```json
{
  "id": "exam001",
  "studentId": "student001",
  "teacherId": "teacher123",
  "processedAtUtc": "2024-01-01T12:00:00Z",
  "totalTasks": 3,
  "correctTasks": 2,
  "tasks": [
    {
      "id": "task1",
      "rawExpression": "2 + 3 = 5",
      "leftExpression": "2 + 3",
      "studentResult": 5,
      "correctResult": 5,
      "isCorrect": true
    }
  ]
}
```

### GET `/api/math/evaluate?expression={expression}`

Evaluates a mathematical expression independently.

**Example**: `/api/math/evaluate?expression=2+3*4`

**Response**:
```json
{
  "expression": "2+3*4",
  "result": 14
}
```

## Building the Solution

To build the entire solution:

```bash
dotnet build
```

To build in Release mode:

```bash
dotnet build --configuration Release
```

## Running Tests

To run the unit tests:

```bash
dotnet test
```

## Storage

**Note**: The current implementation uses **in-memory storage** (`InMemoryExamRepository`). This means:

- All data is stored in memory during runtime
- Data is **lost when the application restarts**
- Suitable for demos, testing, and development
- For production use, consider implementing a persistent storage solution (database) by creating a new repository implementation of `IExamRepository`

## Technology Stack

- **.NET 9.0**: Latest .NET framework
- **ASP.NET Core**: Web framework for both MVC and API
- **C#**: Primary programming language
- **Bootstrap**: Frontend CSS framework (included in Web project)
- **jQuery**: JavaScript library (included in Web project)

## Project Structure

```
StudentMathSystem/
├── StudentMathSystem.Api/              # REST API project
├── StudentMathSystem.Application/       # Application layer (business logic)
├── StudentMathSystem.Domain/            # Domain layer (core models)
├── StudentMathSystem.Infrastructure/    # Infrastructure layer (implementations)
├── StudentMathSystem.Tests/             # Unit test project
├── StudentMathSystem.Web/               # MVC Web application
└── StudentMathSystem.sln               # Solution file
```

## Contributing

This is a clean architecture example project. When extending:

1. Add new domain models/interfaces in `StudentMathSystem.Domain`
2. Implement business logic in `StudentMathSystem.Application`
3. Add infrastructure implementations in `StudentMathSystem.Infrastructure`
4. Create UI endpoints in `StudentMathSystem.Web` or API endpoints in `StudentMathSystem.Api`

## License

This project is provided as-is for educational and demonstration purposes.

