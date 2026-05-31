using SharedContracts.DTOs.Todos.Requests;
using SharedContracts.DTOs.Todos.Responses;
using SharedKernel.Enums;

namespace Shared.Services.Api;

/// <summary>
/// Mock TodoService for UI development when backend is not ready.
/// 
/// Usage:
/// 1. During development: Register MockTodoService
/// 2. Production: Register TodoService
/// 
/// Benefits:
/// - Realistic data for UI testing
/// - Fast development without waiting for API
/// - No code changes when switching to real API
/// </summary>
public class MockTodoService : ITodoService
{
    private readonly List<TodoResponse> _mockTodos;

    public MockTodoService()
    {
        // ✅ Initialize with realistic sample data
        _mockTodos = new List<TodoResponse>
        {
            new TodoResponse(
                Id: Guid.NewGuid(),
                UserId: Guid.NewGuid(),
                Description: "Complete project documentation",
                DueDate: DateTime.UtcNow.AddDays(3),
                Labels: new List<string> { "work", "documentation", "urgent" },
                IsCompleted: false,
                CreatedAt: DateTime.UtcNow.AddDays(-5),
                CompletedAt: null,
                Priority: Priority.High
            ),
            new TodoResponse(
                Id: Guid.NewGuid(),
                UserId: Guid.NewGuid(),
                Description: "Review pull requests",
                DueDate: DateTime.UtcNow.AddDays(1),
                Labels: new List<string> { "code-review", "development" },
                IsCompleted: false,
                CreatedAt: DateTime.UtcNow.AddDays(-2),
                CompletedAt: null,
                Priority: Priority.Medium
            ),
            new TodoResponse(
                Id: Guid.NewGuid(),
                UserId: Guid.NewGuid(),
                Description: "Update dependencies to .NET 10",
                DueDate: DateTime.UtcNow.AddDays(7),
                Labels: new List<string> { "maintenance", "backend" },
                IsCompleted: false,
                CreatedAt: DateTime.UtcNow.AddDays(-1),
                CompletedAt: null,
                Priority: Priority.Normal
            ),
            new TodoResponse(
                Id: Guid.NewGuid(),
                UserId: Guid.NewGuid(),
                Description: "Fix login page UI bugs",
                DueDate: DateTime.UtcNow.AddDays(2),
                Labels: new List<string> { "bug", "ui", "frontend" },
                IsCompleted: true,
                CreatedAt: DateTime.UtcNow.AddDays(-10),
                CompletedAt: DateTime.UtcNow.AddDays(-1),
                Priority: Priority.High
            ),
            new TodoResponse(
                Id: Guid.NewGuid(),
                UserId: Guid.NewGuid(),
                Description: "Write unit tests for TodoService",
                DueDate: DateTime.UtcNow.AddDays(5),
                Labels: new List<string> { "testing", "quality" },
                IsCompleted: false,
                CreatedAt: DateTime.UtcNow.AddDays(-3),
                CompletedAt: null,
                Priority: Priority.Medium
            ),
            new TodoResponse(
                Id: Guid.NewGuid(),
                UserId: Guid.NewGuid(),
                Description: "Deploy to staging environment",
                DueDate: null,
                Labels: new List<string> { "deployment", "devops" },
                IsCompleted: false,
                CreatedAt: DateTime.UtcNow.AddDays(-1),
                CompletedAt: null,
                Priority: Priority.Low
            ),
            new TodoResponse(
                Id: Guid.NewGuid(),
                UserId: Guid.NewGuid(),
                Description: "Optimize database queries",
                DueDate: DateTime.UtcNow.AddDays(14),
                Labels: new List<string> { "performance", "database", "backend" },
                IsCompleted: false,
                CreatedAt: DateTime.UtcNow.AddDays(-7),
                CompletedAt: null,
                Priority: Priority.Normal
            ),
            new TodoResponse(
                Id: Guid.NewGuid(),
                UserId: Guid.NewGuid(),
                Description: "Schedule team standup meeting",
                DueDate: DateTime.UtcNow.AddHours(2),
                Labels: new List<string> { "meeting", "team" },
                IsCompleted: true,
                CreatedAt: DateTime.UtcNow.AddDays(-1),
                CompletedAt: DateTime.UtcNow.AddHours(-3),
                Priority: Priority.Top
            ),
            new TodoResponse(
                Id: Guid.NewGuid(),
                UserId: Guid.NewGuid(),
                Description: "Research new UI component library",
                DueDate: DateTime.UtcNow.AddDays(10),
                Labels: new List<string> { "research", "frontend" },
                IsCompleted: false,
                CreatedAt: DateTime.UtcNow.AddDays(-4),
                CompletedAt: null,
                Priority: Priority.Low
            ),
            new TodoResponse(
                Id: Guid.NewGuid(),
                UserId: Guid.NewGuid(),
                Description: "Refactor authentication module",
                DueDate: DateTime.UtcNow.AddDays(20),
                Labels: new List<string> { "refactoring", "security", "backend" },
                IsCompleted: false,
                CreatedAt: DateTime.UtcNow.AddDays(-15),
                CompletedAt: null,
                Priority: Priority.Medium
            ),
    new TodoResponse(
        Id: Guid.NewGuid(),
        UserId: Guid.NewGuid(),
        Description: "Complete project documentation",
        DueDate: DateTime.UtcNow.AddDays(3),
        Labels: new List<string> { "work", "documentation", "urgent" },
        IsCompleted: false,
        CreatedAt: DateTime.UtcNow.AddDays(-5),
        CompletedAt: null,
        Priority: Priority.High
    ),
    new TodoResponse(
        Id: Guid.NewGuid(),
        UserId: Guid.NewGuid(),
        Description: "Review pull requests",
        DueDate: DateTime.UtcNow.AddDays(1),
        Labels: new List<string> { "code-review", "development" },
        IsCompleted: false,
        CreatedAt: DateTime.UtcNow.AddDays(-2),
        CompletedAt: null,
        Priority: Priority.Medium
    ),
    new TodoResponse(
        Id: Guid.NewGuid(),
        UserId: Guid.NewGuid(),
        Description: "Prepare sprint planning notes",
        DueDate: DateTime.UtcNow.AddDays(2),
        Labels: new List<string> { "planning", "team" },
        IsCompleted: false,
        CreatedAt: DateTime.UtcNow.AddDays(-1),
        CompletedAt: null,
        Priority: Priority.High
    ),
    new TodoResponse(
        Id: Guid.NewGuid(),
        UserId: Guid.NewGuid(),
        Description: "Update project dependencies",
        DueDate: DateTime.UtcNow.AddDays(7),
        Labels: new List<string> { "maintenance", "backend" },
        IsCompleted: false,
        CreatedAt: DateTime.UtcNow.AddDays(-3),
        CompletedAt: null,
        Priority: Priority.Low
    ),
    new TodoResponse(
        Id: Guid.NewGuid(),
        UserId: Guid.NewGuid(),
        Description: "Write unit tests for new feature",
        DueDate: DateTime.UtcNow.AddDays(4),
        Labels: new List<string> { "testing", "quality" },
        IsCompleted: false,
        CreatedAt: DateTime.UtcNow.AddDays(-2),
        CompletedAt: null,
        Priority: Priority.High
    ),
    new TodoResponse(
        Id: Guid.NewGuid(),
        UserId: Guid.NewGuid(),
        Description: "Organize team retrospective",
        DueDate: DateTime.UtcNow.AddDays(6),
        Labels: new List<string> { "meeting", "team" },
        IsCompleted: false,
        CreatedAt: DateTime.UtcNow.AddDays(-4),
        CompletedAt: null,
        Priority: Priority.Medium
    ),
    new TodoResponse(
        Id: Guid.NewGuid(),
        UserId: Guid.NewGuid(),
        Description: "Fix bug in authentication flow",
        DueDate: DateTime.UtcNow.AddDays(2),
        Labels: new List<string> { "bugfix", "security" },
        IsCompleted: false,
        CreatedAt: DateTime.UtcNow.AddDays(-1),
        CompletedAt: null,
        Priority: Priority.High
    ),
    new TodoResponse(
        Id: Guid.NewGuid(),
        UserId: Guid.NewGuid(),
        Description: "Design new landing page",
        DueDate: DateTime.UtcNow.AddDays(10),
        Labels: new List<string> { "design", "frontend" },
        IsCompleted: false,
        CreatedAt: DateTime.UtcNow.AddDays(-6),
        CompletedAt: null,
        Priority: Priority.Medium
    ),
    new TodoResponse(
        Id: Guid.NewGuid(),
        UserId: Guid.NewGuid(),
        Description: "Conduct user interviews",
        DueDate: DateTime.UtcNow.AddDays(8),
        Labels: new List<string> { "UX", "research" },
        IsCompleted: false,
        CreatedAt: DateTime.UtcNow.AddDays(-3),
        CompletedAt: null,
        Priority: Priority.Low
    ),
    new TodoResponse(
        Id: Guid.NewGuid(),
        UserId: Guid.NewGuid(),
        Description: "Optimize database queries",
        DueDate: DateTime.UtcNow.AddDays(5),
        Labels: new List<string> { "performance", "backend" },
        IsCompleted: false,
        CreatedAt: DateTime.UtcNow.AddDays(-2),
        CompletedAt: null,
        Priority: Priority.High
    ),
    new TodoResponse(
        Id: Guid.NewGuid(),
        UserId: Guid.NewGuid(),
        Description: "Prepare demo for stakeholders",
        DueDate: DateTime.UtcNow.AddDays(3),
        Labels: new List<string> { "presentation", "demo" },
        IsCompleted: false,
        CreatedAt: DateTime.UtcNow.AddDays(-1),
        CompletedAt: null,
        Priority: Priority.High
    ),
    new TodoResponse(
        Id: Guid.NewGuid(),
        UserId: Guid.NewGuid(),
        Description: "Update CI/CD pipeline",
        DueDate: DateTime.UtcNow.AddDays(9),
        Labels: new List<string> { "devops", "automation" },
        IsCompleted: false,
        CreatedAt: DateTime.UtcNow.AddDays(-7),
        CompletedAt: null,
        Priority: Priority.Medium
    ),
    new TodoResponse(
        Id: Guid.NewGuid(),
        UserId: Guid.NewGuid(),
        Description: "Refactor legacy code",
        DueDate: DateTime.UtcNow.AddDays(12),
        Labels: new List<string> { "refactor", "cleanup" },
        IsCompleted: false,
        CreatedAt: DateTime.UtcNow.AddDays(-10),
        CompletedAt: null,
        Priority: Priority.Low
    ),
    new TodoResponse(
        Id: Guid.NewGuid(),
        UserId: Guid.NewGuid(),
        Description: "Plan team building activity",
        DueDate: DateTime.UtcNow.AddDays(15),
        Labels: new List<string> { "HR", "team" },
        IsCompleted: false,
        CreatedAt: DateTime.UtcNow.AddDays(-5),
        CompletedAt: null,
        Priority: Priority.Low
        )

        };
    }

    /// <summary>
    /// Simulate API delay (200-500ms) for realistic behavior
    /// </summary>
    private async Task SimulateApiDelay()
    {
#pragma warning disable CA5394
        await Task.Delay(Random.Shared.Next(200, 500));
#pragma warning restore CA5394
    }

    public async Task<List<TodoResponse>> GetAllAsync()
    {
        await SimulateApiDelay();
        return _mockTodos.OrderByDescending(t => t.CreatedAt).ToList();
    }

    public async Task<TodoResponse?> GetByIdAsync(Guid todoId)
    {
        await SimulateApiDelay();
        return _mockTodos.FirstOrDefault(t => t.Id == todoId);
    }

    public async Task<TodoResponse?> CreateAsync(CreateTodoRequest request)
    {
        await SimulateApiDelay();

        var newTodo = new TodoResponse(
            Id: Guid.NewGuid(),
            UserId: Guid.NewGuid(),
            Description: request.Description,
            DueDate: request.DueDate,
            Labels: request.Labels ?? new List<string>(),
            IsCompleted: false,
            CreatedAt: DateTime.UtcNow,
            CompletedAt: null,
            Priority: request.Priority
        );

        _mockTodos.Add(newTodo);
        return newTodo;
    }

    public async Task PatchAsync(Guid todoId, PatchTodoRequest request)
    {
        await SimulateApiDelay();

        TodoResponse? todo = _mockTodos.FirstOrDefault(t => t.Id == todoId);
        if (todo == null)
        { return; }

        // Update the todo with patched fields
        int index = _mockTodos.IndexOf(todo);
        _mockTodos[index] = todo with
        {
            Description = request.Description ?? todo.Description,
            DueDate = request.DueDate ?? todo.DueDate,
            Labels = request.Labels ?? todo.Labels,
            Priority = request.Priority ?? todo.Priority,
            IsCompleted = request.IsCompleted ?? todo.IsCompleted,
            CompletedAt = request.IsCompleted == true ? DateTime.UtcNow : todo.CompletedAt
        };
    }

    public async Task UpdateAsync(Guid todoId, UpdateTodoRequest request)
    {
        await SimulateApiDelay();

        TodoResponse? todo = _mockTodos.FirstOrDefault(t => t.Id == todoId);
        if (todo == null)
        { return; }

        int index = _mockTodos.IndexOf(todo);
        _mockTodos[index] = todo with
        {
            Description = request.Description,
            DueDate = request.DueDate,
            Labels = request.Labels ?? new List<string>(),
            Priority = request.Priority
        };
    }

    public async Task DeleteAsync(Guid todoId)
    {
        await SimulateApiDelay();
        _mockTodos.RemoveAll(t => t.Id == todoId);
    }

    public async Task<TodoResponse?> CopyAsync(Guid todoId)
    {
        await SimulateApiDelay();

        TodoResponse? originalTodo = _mockTodos.FirstOrDefault(t => t.Id == todoId);
        if (originalTodo == null)
        { return null; }

        TodoResponse copiedTodo = originalTodo with
        {
            Id = Guid.NewGuid(),
            Description = $"{originalTodo.Description} (Copy)",
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow,
            CompletedAt = null
        };

        _mockTodos.Add(copiedTodo);
        return copiedTodo;
    }
}
