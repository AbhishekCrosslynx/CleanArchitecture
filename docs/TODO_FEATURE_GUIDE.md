# Todo Feature - Implementation Guide

## 📋 Overview

This document explains the **complete Todo CRUD feature** implementation using **Vertical Slice Architecture**, **State Container Pattern**, and **MudBlazor DataGrid**.

---

## 🏗️ Architecture Pattern

```
┌─────────────┐
│  Component  │  ← UI Layer (Blazor Pages/Dialogs)
└──────┬──────┘
	   │ subscribes to changes
	   ↓
┌─────────────┐
│    State    │  ← State Container (Caching + Notifications)
└──────┬──────┘
	   │ calls
	   ↓
┌─────────────┐
│  Service    │  ← API Service (HTTP calls)
└──────┬──────┘
	   │
	   ↓
┌─────────────┐
│   Backend   │  ← Web API
└─────────────┘
```

---

## 📁 File Structure (Vertical Slice)

```
src/UI/Shared/
  ├── Pages/
  │   └── Todos/                        # ✅ Feature-based folder
  │       ├── TodosPage.razor           # Main listing page
  │       ├── TodosPage.razor.cs        # Code-behind
  │       └── Components/               # Feature-specific components
  │           ├── CreateTodoDialog.razor
  │           ├── EditTodoDialog.razor
  │           └── DeleteTodoDialog.razor
  │
  ├── State/
  │   └── TodoState.cs                  # State container (caching + events)
  │
  └── Services/
	  └── Api/
		  ├── ITodoService.cs           # Interface for DI
		  ├── TodoService.cs            # Real API implementation
		  └── MockTodoService.cs        # Mock data for development
```

---

## 🔑 Key Concepts

### **1️⃣ State Container Pattern**

**Why?**
- ✅ **Reduces API calls** (caching)
- ✅ **Single source of truth** (shared data)
- ✅ **Auto-refresh UI** (change notifications)

**Example:**
```csharp
// Component subscribes to state changes
protected override async Task OnInitializedAsync()
{
	TodoState.OnChange += HandleStateChanged;  // ← Subscribe
	await TodoState.LoadAsync();               // ← Load (uses cache)
}

// State notifies all subscribers when data changes
private void HandleStateChanged(object? sender, EventArgs e)
{
	StateHasChanged();  // ← Re-render UI
}
```

**When to use State vs Direct Service:**

| Scenario | Use |
|----------|-----|
| Simple form (login) | Direct Service |
| Shared data (todos shown in multiple places) | State Container |
| Need caching | State Container |
| CRM/SaaS application | State Container |

---

### **2️⃣ Mock Service for Development**

**Problem:**
- Backend not ready
- Need to see UI with realistic data
- Want fast iteration

**Solution: Swap Service Implementation**

```csharp
// Development: Use mock data
if (isDevelopment)
{
	services.AddScoped<ITodoService, MockTodoService>();
}
else
{
	services.AddScoped<ITodoService, TodoService>();
}
```

**Benefits:**
- ✅ No code changes in components/state
- ✅ Realistic data during development
- ✅ Fast UI iteration without API
- ✅ Same interface for both implementations

---

### **3️⃣ PUT vs PATCH**

**PUT (Full Update):**
```csharp
// User edits all fields in a form
await TodoState.UpdateAsync(todoId, new UpdateTodoRequest(
	Description: "New description",
	DueDate: newDate,
	Labels: newLabels,
	Priority: newPriority
));
```

**PATCH (Partial Update):**
```csharp
// User toggles one checkbox
await TodoState.PatchAsync(todoId, new PatchTodoRequest
{
	IsCompleted = true  // ← Only this field
});
```

---

### **4️⃣ Responsibility Separation**

| Layer | Responsibility | Example |
|-------|----------------|---------|
| **Component** | UI presentation | Show snackbar |
| **State** | Data management | Cache todos |
| **Service** | HTTP calls | POST /api/todos |

**Why?**
- State should be **UI-agnostic** (reusable)
- Different components may want different UI feedback
- Easier testing

---

## 🚀 Features Implemented

### **Main Page (`TodosPage.razor`)**

✅ **MudDataGrid** with:
- Sorting (multi-column)
- Filtering (inline search)
- Pagination
- Priority badges (color-coded)
- Status icons (completed/pending)
- Overdue indicators
- Quick toggle completion
- Row actions (Edit, Copy, Delete)

✅ **Search** with real-time filtering

✅ **State-based rendering**:
- No redundant data copies
- Direct binding to `TodoState.Todos`
- Automatic refresh on state changes

### **Create Dialog**

✅ Features:
- Description (required, max 500 chars)
- Priority selection (visual chips)
- Due date picker
- Labels (comma-separated input)
- Form validation

✅ Uses `TodoState.CreateAsync()`

### **Edit Dialog**

✅ Features:
- Pre-filled form with existing data
- Completion status toggle
- Smart API calls:
  - **PATCH** if only completion changed
  - **PUT** for full update
- Metadata display (created date, completed date)

✅ Uses `TodoState.UpdateAsync()` / `PatchAsync()`

### **Delete Dialog**

✅ Features:
- Confirmation with todo details
- Priority/status/labels display
- Warning message

✅ Uses `TodoState.DeleteAsync()`

---

## 📊 Data Flow Examples

### **Loading Todos**

```
1. Component:  OnInitializedAsync() → TodoState.LoadAsync()
2. State:      Check if cached → If not, call service
3. Service:    GET /api/todos
4. State:      Cache response → Notify subscribers
5. Component:  HandleStateChanged() → Re-render
```

### **Creating Todo**

```
1. Component:  OpenCreateDialog()
2. Dialog:     User fills form → TodoState.CreateAsync()
3. State:      Call service → Add to cache → Notify
4. Component:  Auto-refreshes (subscribed to OnChange)
5. Dialog:     Close with success
6. Component:  Show snackbar
```

### **Toggle Completion**

```
1. Component:  ToggleComplete() → TodoState.PatchAsync()
2. State:      Call service (PATCH) → Update cache (optimistic)
3. Component:  Auto-refreshes
4. Component:  Show snackbar
```

---

## 🔧 Configuration

### **Switch Between Mock and Real API**

**File:** `src/UI/Shared/Authentication/AuthenticationServiceExtensions.cs`

```csharp
// Development: Use mock data
if (isDevelopment)
{
	services.AddScoped<ITodoService, MockTodoService>();
}
else
{
	services.AddScoped<ITodoService, TodoService>();
}
```

**How to toggle:**
- Development environment → Uses `MockTodoService`
- Production environment → Uses real `TodoService`

---

## 🎨 UI/UX Features

✅ **Visual Priority Indicators:**
- Low: Default color
- Normal: Info (blue)
- Medium: Warning (orange)
- High: Error (red)
- Top: Error (red, prominent)

✅ **Status Icons:**
- Completed: Green checkmark
- Pending: Gray circle

✅ **Overdue Warning:**
- Red text + "Overdue" badge for past due dates

✅ **Loading States:**
- Skeleton loading in DataGrid
- Spinner in dialogs during save

✅ **Empty State:**
- Friendly message when no todos exist

---

## 🧪 Testing Approach

### **Mock Data Scenarios**

The `MockTodoService` includes:
- ✅ 10 sample todos
- ✅ Various priorities (Low, Normal, Medium, High, Top)
- ✅ Different statuses (completed/pending)
- ✅ Overdue tasks
- ✅ Tasks with/without labels
- ✅ Tasks with/without due dates

**Use this to test:**
- DataGrid sorting/filtering
- Priority color coding
- Overdue indicators
- Status toggles
- Search functionality

---

## 📖 Best Practices Followed

### ✅ **Microsoft Recommendations:**
1. State container for shared data
2. Interface-based DI for testability
3. Vertical slice architecture for features
4. MudBlazor for enterprise UI

### ✅ **Industry Standards:**
1. Single responsibility (Component ≠ State ≠ Service)
2. Dependency injection
3. Event-based notifications
4. Optimistic UI updates

### ✅ **Performance Optimizations:**
1. Caching in state (reduces API calls)
2. Change notifications (no polling)
3. Lazy loading (dialog components)
4. Efficient filtering (computed properties)

---

## 🔄 When Backend is Ready

**Steps to switch to real API:**

1. ✅ **Already done:** Interface (`ITodoService`) exists
2. ✅ **Already done:** Real service (`TodoService`) implemented
3. ✅ **Change one line:**
   ```csharp
   // In AuthenticationServiceExtensions.cs
   services.AddScoped<ITodoService, TodoService>();  // ← Use real service
   ```

**No other code changes needed!**

---

## 🎯 Summary

| Aspect | Implementation |
|--------|----------------|
| **Architecture** | Vertical Slice (feature folders) |
| **State Management** | State Container with events |
| **Data Source** | Swappable (Mock/Real via DI) |
| **UI Framework** | MudBlazor DataGrid |
| **API Calls** | Reduced via caching |
| **Responsibility** | Component (UI) / State (Data) / Service (HTTP) |

---

## 🚀 Next Steps

1. ✅ Run the application
2. ✅ Navigate to `/todos`
3. ✅ See mock data in DataGrid
4. ✅ Test Create/Edit/Delete operations
5. ✅ Observe state updates (auto-refresh)
6. ✅ When backend ready → switch to `TodoService`

---

## 📚 Additional Resources

- [Microsoft Blazor State Management](https://learn.microsoft.com/en-us/aspnet/core/blazor/state-management)
- [MudBlazor DataGrid](https://mudblazor.com/components/datagrid)
- [Vertical Slice Architecture](https://jimmybogard.com/vertical-slice-architecture/)
- [PATCH vs PUT](https://www.rfc-editor.org/rfc/rfc5789)

---

**Created by:** GitHub Copilot  
**Date:** January 2025  
**Version:** 1.0
