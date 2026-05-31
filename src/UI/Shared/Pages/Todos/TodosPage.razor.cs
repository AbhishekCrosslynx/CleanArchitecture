using MudBlazor;
using Shared.Pages.Todos.Components;
using Shared.State;
using SharedContracts.DTOs.Todos.Requests;
using SharedContracts.DTOs.Todos.Responses;
using SharedKernel.Enums;

namespace Shared.Pages.Todos;

public partial class TodosPage : IDisposable
{
    private MudDataGrid<TodoResponse>? _dataGrid;
    private string _searchString = string.Empty;
    //private int _filteredCount;

    // Custom filter state
    private bool? _statusFilter;
    private Priority? _priorityFilter;
    private string? _labelFilter;
    private string? _dueDateFilter;

    protected override async Task OnInitializedAsync()
    {
        // Subscribe to state changes for auto-refresh
        TodoState.OnChange += HandleStateChanged;

        // Load todos (uses cache if already loaded)
        await TodoState.LoadAsync();
        //UpdateFilteredCount();
    }

    /// <summary>
    /// MudBlazor QuickFilter for multi-field search in toolbar
    /// Searches across description and labels simultaneously
    /// </summary>
    private Func<TodoResponse, bool> _quickFilter => x =>
    {
        if (string.IsNullOrWhiteSpace(_searchString))
        {
            return true;
        }

        // Search across description and labels
        bool matchesDescription = x.Description.Contains(_searchString, StringComparison.OrdinalIgnoreCase);
        bool matchesLabels = x.Labels.Any(l => l.Contains(_searchString, StringComparison.OrdinalIgnoreCase));

        return matchesDescription || matchesLabels;
    };

    /// <summary>
    /// Apply all active filters to the todo list
    /// This is the MudBlazor-recommended approach for custom filtering
    /// </summary>
    private IEnumerable<TodoResponse> GetFilteredTodos()
    {
        IEnumerable<TodoResponse> filtered = TodoState.Todos;

        // Apply status filter
        if (_statusFilter.HasValue)
        {
            filtered = filtered.Where(t => t.IsCompleted == _statusFilter.Value);
        }

        // Apply priority filter
        if (_priorityFilter.HasValue)
        {
            filtered = filtered.Where(t => t.Priority == _priorityFilter.Value);
        }

        // Apply label filter
        if (!string.IsNullOrWhiteSpace(_labelFilter))
        {
            filtered = filtered.Where(t =>
                t.Labels.Any(l => l.Contains(_labelFilter, StringComparison.OrdinalIgnoreCase))
            );
        }

        // Apply due date filter with smart ranges
        if (!string.IsNullOrWhiteSpace(_dueDateFilter))
        {
            DateTime today = DateTime.UtcNow.Date;
            DateTime endOfWeek = today.AddDays(7 - (int)today.DayOfWeek);
            DateTime nextWeekEnd = endOfWeek.AddDays(7);

            filtered = _dueDateFilter switch
            {
                "overdue" => filtered.Where(t => t.DueDate.HasValue && !t.IsCompleted && t.DueDate.Value < DateTime.UtcNow),
                "today" => filtered.Where(t => t.DueDate.HasValue && t.DueDate.Value.Date == today),
                "this-week" => filtered.Where(t => t.DueDate.HasValue && t.DueDate.Value.Date >= today && t.DueDate.Value.Date <= endOfWeek),
                "next-week" => filtered.Where(t => t.DueDate.HasValue && t.DueDate.Value.Date > endOfWeek && t.DueDate.Value.Date <= nextWeekEnd),
                "no-date" => filtered.Where(t => !t.DueDate.HasValue),
                _ => filtered
            };
        }

        return filtered;
    }

    private void HandleStateChanged(object? sender, EventArgs e)
    {
        //UpdateFilteredCount();
        InvokeAsync(StateHasChanged);
    }

    //private void UpdateFilteredCount()
    //{
    //    IEnumerable<TodoResponse> todos = GetFilteredTodos();
    //    _filteredCount = _quickFilter != null
    //        ? todos.Count(_quickFilter)
    //        : todos.Count();
    //}

    private async Task RefreshData()
    {
        await TodoState.LoadAsync(forceRefresh: true);
        //UpdateFilteredCount();
    }

    private async Task ClearAllFilters()
    {
        _searchString = string.Empty;
        _statusFilter = null;
        _priorityFilter = null;
        _labelFilter = null;
        _dueDateFilter = null;

        if (_dataGrid != null)
        {
            await _dataGrid.ClearFiltersAsync();
        }

        //UpdateFilteredCount();
    }

    private async Task OpenCreateDialog()
    {
        var options = new DialogOptions
        {
            MaxWidth = MaxWidth.Medium,
            FullWidth = true,
            CloseButton = true
        };

        IDialogReference dialog = await DialogService.ShowAsync<CreateTodoDialog>("Create New Todo", options);
        DialogResult? result = await dialog.Result;

        if (result != null && !result.Canceled)
        {
            Snackbar.Add("Todo created successfully!", MudBlazor.Severity.Success);
        }
    }

    private async Task OpenEditDialog(TodoResponse todo)
    {
        var parameters = new DialogParameters
        {
            { nameof(EditTodoDialog.Todo), todo }
        };

        var options = new DialogOptions
        {
            MaxWidth = MaxWidth.Medium,
            FullWidth = true,
            CloseButton = true
        };

        IDialogReference dialog = await DialogService.ShowAsync<EditTodoDialog>("Edit Todo", parameters, options);
        DialogResult? result = await dialog.Result;

        if (result != null && !result.Canceled)
        {
            Snackbar.Add("Todo updated successfully!", MudBlazor.Severity.Success);
        }
    }

    private async Task OpenDeleteDialog(TodoResponse todo)
    {
        var parameters = new DialogParameters
        {
            { nameof(DeleteTodoDialog.Todo), todo }
        };

        var options = new DialogOptions
        {
            MaxWidth = MaxWidth.Small,
            CloseButton = true
        };

        IDialogReference dialog = await DialogService.ShowAsync<DeleteTodoDialog>("Delete Todo", parameters, options);
        DialogResult? result = await dialog.Result;

        if (result != null && !result.Canceled)
        {
            Snackbar.Add("Todo deleted successfully!", MudBlazor.Severity.Success);
        }
    }

    private async Task ToggleComplete(TodoResponse todo)
    {
        try
        {
            var patchRequest = new PatchTodoRequest
            {
                IsCompleted = !todo.IsCompleted
            };

            await TodoState.PatchAsync(todo.Id, patchRequest);

            Snackbar.Add(
                todo.IsCompleted ? "Todo marked as pending" : "Todo completed!",
                MudBlazor.Severity.Success
            );
        }
        catch (Exception ex)
        {
            Snackbar.Add($"Failed to update todo: {ex.Message}", MudBlazor.Severity.Error);
        }
    }

    private async Task CopyTodo(Guid todoId)
    {
        try
        {
            TodoResponse? copiedTodo = await TodoState.CopyAsync(todoId);
            if (copiedTodo != null)
            {
                Snackbar.Add("Todo copied successfully!", MudBlazor.Severity.Success);
            }
        }
        catch (Exception ex)
        {
            Snackbar.Add($"Failed to copy todo: {ex.Message}", MudBlazor.Severity.Error);
        }
    }

    private Color GetPriorityColor(Priority priority)
    {
        return priority switch
        {
            Priority.Low => Color.Default,
            Priority.Normal => Color.Info,
            Priority.Medium => Color.Warning,
            Priority.High => Color.Error,
            Priority.Top => Color.Error,
            _ => Color.Default
        };
    }

    private string GetPriorityIcon(Priority priority)
    {
        return priority switch
        {
            Priority.Low => Icons.Material.Filled.ArrowDownward,
            Priority.Normal => Icons.Material.Filled.DragHandle,
            Priority.Medium => Icons.Material.Filled.PriorityHigh,
            Priority.High => Icons.Material.Filled.KeyboardDoubleArrowUp,
            Priority.Top => Icons.Material.Filled.Flag,
            _ => Icons.Material.Filled.Circle
        };
    }

    private string GetPriorityDisplayName(Priority priority)
    {
        return priority switch
        {
            Priority.Low => "Low",
            Priority.Normal => "Normal",
            Priority.Medium => "Medium",
            Priority.High => "High",
            Priority.Top => "Critical",
            _ => priority.ToString()
        };
    }

    private static Color GetDueDateColor(bool isOverdue, bool isDueToday)
    {
        if (isOverdue)
        {
            return Color.Error;
        }

        if (isDueToday)
        {
            return Color.Warning;
        }

        return Color.Default;
    }

    private string GetRelativeTime(DateTime dateTime)
    {
        TimeSpan timeSpan = DateTime.UtcNow - dateTime;

        if (timeSpan.TotalMinutes < 1)
        {
            return "Just now";
        }

        if (timeSpan.TotalMinutes < 60)
        {
            return $"{(int)timeSpan.TotalMinutes}m ago";
        }

        if (timeSpan.TotalHours < 24)
        {
            return $"{(int)timeSpan.TotalHours}h ago";
        }

        if (timeSpan.TotalDays < 7)
        {
            return $"{(int)timeSpan.TotalDays}d ago";
        }

        if (timeSpan.TotalDays < 30)
        {
            return $"{(int)(timeSpan.TotalDays / 7)}w ago";
        }

        return dateTime.ToLocalTime().ToString("MMM dd, yyyy", System.Globalization.CultureInfo.InvariantCulture);
    }

    public void Dispose()
    {
        // ✅ IMPORTANT: Unsubscribe to prevent memory leaks
        TodoState.OnChange -= HandleStateChanged;
    }
}
