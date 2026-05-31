using SharedContracts.DTOs.Todos.Requests;
using SharedContracts.DTOs.Todos.Responses;
using SharedKernel.Enums;
using Shared.Services.Api;

namespace Shared.State;

/// <summary>
/// State container for Todo feature.
/// 
/// Responsibilities:
/// - Caches todos in memory (reduces API calls)
/// - Notifies components when data changes
/// - Coordinates CRUD operations
/// - Single source of truth for all Todo components
/// 
/// Benefits:
/// - Multiple components can subscribe to same data
/// - API calls only happen once (first load)
/// - Automatic UI refresh when data changes
/// </summary>
public class TodoState
{
    private readonly ITodoService _todoService;
    private List<TodoResponse> _todos = new();
    private bool _isLoaded;

    public TodoState(ITodoService todoService)
    {
        _todoService = todoService;
    }

    // Expose data as read-only
    public IReadOnlyList<TodoResponse> Todos => _todos.AsReadOnly();
    public bool IsLoading { get; private set; }
    public string? ErrorMessage { get; private set; }

    // Event to notify subscribers when state changes
    public event EventHandler? OnChange;

    /// <summary>
    /// Load todos from API (only if not already loaded - caching!)
    /// </summary>
    public async Task LoadAsync(bool forceRefresh = false)
    {
        // ✅ CACHING: Don't reload if already loaded (unless forced)
        if (_isLoaded && !forceRefresh)
        {
            return;
        }

        IsLoading = true;
        ErrorMessage = null;
        NotifyStateChanged();

        try
        {
            _todos = await _todoService.GetAllAsync();
            _isLoaded = true;
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsLoading = false;
            NotifyStateChanged();
        }
    }

    /// <summary>
    /// Create a new todo and update local cache
    /// </summary>
    public async Task<TodoResponse?> CreateAsync(CreateTodoRequest request)
    {
        IsLoading = true;
        NotifyStateChanged();

        try
        {
            TodoResponse? newTodo = await _todoService.CreateAsync(request);
            if (newTodo != null)
            {
                _todos.Add(newTodo); // ✅ Update cache immediately
            }
            return newTodo;
        }
        finally
        {
            IsLoading = false;
            NotifyStateChanged();
        }
    }

    /// <summary>
    /// Update existing todo
    /// </summary>
    public async Task UpdateAsync(Guid todoId, UpdateTodoRequest request)
    {
        IsLoading = true;
        NotifyStateChanged();

        try
        {
            await _todoService.UpdateAsync(todoId, request);

            // ✅ Update cache: Reload the specific todo
            TodoResponse? updated = await _todoService.GetByIdAsync(todoId);
            if (updated != null)
            {
                int index = _todos.FindIndex(t => t.Id == todoId);
                if (index >= 0)
                {
                    _todos[index] = updated;
                }
            }
        }
        finally
        {
            IsLoading = false;
            NotifyStateChanged();
        }
    }

    /// <summary>
    /// Partially update todo (e.g., toggle completion)
    /// </summary>
    public async Task PatchAsync(Guid todoId, PatchTodoRequest request)
    {
        IsLoading = true;
        NotifyStateChanged();

        try
        {
            await _todoService.PatchAsync(todoId, request);

            // ✅ Optimistic update: Update cache immediately
            TodoResponse? todo = _todos.FirstOrDefault(t => t.Id == todoId);
            if (todo != null && request.IsCompleted.HasValue)
            {
                // Create updated record (since TodoResponse is a record)
                int index = _todos.FindIndex(t => t.Id == todoId);
                if (index >= 0)
                {
                    _todos[index] = todo with 
                    { 
                        IsCompleted = request.IsCompleted.Value,
                        CompletedAt = request.IsCompleted.Value ? DateTime.UtcNow : null
                    };
                }
            }
        }
        finally
        {
            IsLoading = false;
            NotifyStateChanged();
        }
    }

    /// <summary>
    /// Delete a todo
    /// </summary>
    public async Task DeleteAsync(Guid todoId)
    {
        IsLoading = true;
        NotifyStateChanged();

        try
        {
            await _todoService.DeleteAsync(todoId);

            // ✅ Update cache: Remove from list
            _todos.RemoveAll(t => t.Id == todoId);
        }
        finally
        {
            IsLoading = false;
            NotifyStateChanged();
        }
    }

    /// <summary>
    /// Copy a todo
    /// </summary>
    public async Task<TodoResponse?> CopyAsync(Guid todoId)
    {
        IsLoading = true;
        NotifyStateChanged();

        try
        {
            TodoResponse? copied = await _todoService.CopyAsync(todoId);
            if (copied != null)
            {
                _todos.Add(copied); // ✅ Add to cache
            }
            return copied;
        }
        finally
        {
            IsLoading = false;
            NotifyStateChanged();
        }
    }

    /// <summary>
    /// Notify all subscribers that state has changed
    /// </summary>
    private void NotifyStateChanged() => OnChange?.Invoke(this, EventArgs.Empty);

    /// <summary>
    /// Clear cache (e.g., on logout)
    /// </summary>
    public void Clear()
    {
        _todos.Clear();
        _isLoaded = false;
        ErrorMessage = null;
        NotifyStateChanged();
    }
}
