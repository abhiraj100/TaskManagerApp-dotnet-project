using TaskManagerApp.Models;

namespace TaskManagerApp.Services;

// Defining an interface (a "contract") rather than talking to
// InMemoryTaskService directly is a core ASP.NET Core pattern.
//
// Why bother?
//   - The controller only knows about ITaskService, not HOW tasks
//     are stored. Today it's an in-memory list; tomorrow you could
//     swap in a real database (e.g. Entity Framework Core) by writing
//     a new class that implements this same interface — no controller
//     code changes needed.
//   - It makes unit testing easy: tests can inject a fake
//     implementation instead of hitting real storage.
public interface ITaskService
{
    IEnumerable<TaskItem> GetAll();
    TaskItem? GetById(int id);
    TaskItem Add(TaskItem task);
    bool Update(TaskItem task);
    bool Delete(int id);
}
