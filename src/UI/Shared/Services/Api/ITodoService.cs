using SharedContracts.DTOs.Todos.Requests;
using SharedContracts.DTOs.Todos.Responses;

namespace Shared.Services.Api;

/// <summary>
/// Interface for TodoService to enable easy swapping between mock and real implementations.
/// 
/// Pattern: Dependency Injection with interface abstraction
/// 
/// Usage:
/// - Development: services.AddScoped<ITodoService, MockTodoService>();
/// - Production:  services.AddScoped<ITodoService, TodoService>();
/// </summary>
public interface ITodoService
{
    Task<List<TodoResponse>> GetAllAsync();
    Task<TodoResponse?> GetByIdAsync(Guid todoId);
    Task<TodoResponse?> CreateAsync(CreateTodoRequest request);
    Task PatchAsync(Guid todoId, PatchTodoRequest request);
    Task UpdateAsync(Guid todoId, UpdateTodoRequest request);
    Task DeleteAsync(Guid todoId);
    Task<TodoResponse?> CopyAsync(Guid todoId);
}
