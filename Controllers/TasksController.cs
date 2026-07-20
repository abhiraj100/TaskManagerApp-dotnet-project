using Microsoft.AspNetCore.Mvc;
using TaskManagerApp.Models;
using TaskManagerApp.Services;

namespace TaskManagerApp.Controllers;

// This controller demonstrates the full CRUD cycle (Create, Read,
// Update, Delete) using the classic ASP.NET Core MVC pattern:
// each action returns either a View (for GET, to show a form/page)
// or a RedirectToAction (after a POST, to avoid duplicate form
// submissions on refresh — the "Post/Redirect/Get" pattern).
public class TasksController : Controller
{
    private readonly ITaskService _taskService;

    // Constructor injection: ASP.NET Core sees that TasksController
    // needs an ITaskService and automatically hands it the
    // InMemoryTaskService instance we registered in Program.cs.
    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    // GET /Tasks
    public IActionResult Index()
    {
        var tasks = _taskService.GetAll();
        return View(tasks);
    }

    // GET /Tasks/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST /Tasks/Create
    [HttpPost]
    [ValidateAntiForgeryToken] // Protects against Cross-Site Request Forgery attacks
    public IActionResult Create(TaskItem task)
    {
        // ModelState.IsValid checks all the [Required]/[StringLength] etc.
        // attributes defined on TaskItem. If validation fails, we
        // re-show the form with the entered values and error messages.
        if (!ModelState.IsValid)
        {
            return View(task);
        }

        _taskService.Add(task);
        TempData["Message"] = $"Task \"{task.Title}\" was created.";
        return RedirectToAction(nameof(Index));
    }

    // GET /Tasks/Edit/5
    public IActionResult Edit(int id)
    {
        var task = _taskService.GetById(id);
        if (task is null)
        {
            return NotFound();
        }
        return View(task);
    }

    // POST /Tasks/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, TaskItem task)
    {
        if (id != task.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(task);
        }

        var updated = _taskService.Update(task);
        if (!updated)
        {
            return NotFound();
        }

        TempData["Message"] = $"Task \"{task.Title}\" was updated.";
        return RedirectToAction(nameof(Index));
    }

    // GET /Tasks/Delete/5
    // Shows a confirmation page before actually deleting anything.
    public IActionResult Delete(int id)
    {
        var task = _taskService.GetById(id);
        if (task is null)
        {
            return NotFound();
        }
        return View(task);
    }

    // POST /Tasks/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        _taskService.Delete(id);
        TempData["Message"] = "Task was deleted.";
        return RedirectToAction(nameof(Index));
    }

    // POST /Tasks/ToggleComplete/5
    // A small AJAX-friendly-style endpoint: flips IsComplete and
    // redirects back. (Could be swapped for a JSON API + fetch() call.)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ToggleComplete(int id)
    {
        var task = _taskService.GetById(id);
        if (task is null)
        {
            return NotFound();
        }

        task.IsComplete = !task.IsComplete;
        _taskService.Update(task);
        return RedirectToAction(nameof(Index));
    }
}
