using System.Collections.Concurrent;
using TaskManagerApp.Models;

namespace TaskManagerApp.Services;

// A simple, thread-safe, in-memory store for TaskItems.
//
// Because this is registered as a Singleton in Program.cs, ASP.NET Core
// creates exactly ONE instance of this class and reuses it for every
// request for the lifetime of the app. That's why it's safe (and
// necessary) to keep the task list as a field here — if it were
// re-created per request, every list would start empty again.
//
// NOTE: Data is lost when the app restarts, since nothing is written to
// disk or a database. This is intentional — it keeps the starter
// project runnable with zero setup. See README.md "Next Steps" for how
// to swap this out for a real database with Entity Framework Core.
public class InMemoryTaskService : ITaskService
{
    private readonly ConcurrentDictionary<int, TaskItem> _tasks = new();
    private int _nextId = 1;

    public InMemoryTaskService()
    {
        // Seed a couple of sample tasks so the app isn't empty on first run.
        Add(new TaskItem { Title = "Explore the project structure", Description = "Look through Controllers, Models, Views and Services.", IsComplete = false });
        Add(new TaskItem { Title = "Run the app", Description = "Use 'dotnet run' and open the browser.", IsComplete = false });
        Add(new TaskItem { Title = "Read the README", Description = "It explains every part of this project.", IsComplete = true });
    }

    public IEnumerable<TaskItem> GetAll() =>
        _tasks.Values.OrderBy(t => t.IsComplete).ThenBy(t => t.DueDate);

    public TaskItem? GetById(int id) =>
        _tasks.TryGetValue(id, out var task) ? task : null;

    public TaskItem Add(TaskItem task)
    {
        task.Id = _nextId++;
        _tasks[task.Id] = task;
        return task;
    }

    public bool Update(TaskItem task)
    {
        if (!_tasks.ContainsKey(task.Id))
            return false;

        _tasks[task.Id] = task;
        return true;
    }

    public bool Delete(int id) => _tasks.TryRemove(id, out _);
}
