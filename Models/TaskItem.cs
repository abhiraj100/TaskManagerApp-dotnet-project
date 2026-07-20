using System.ComponentModel.DataAnnotations;

namespace TaskManagerApp.Models;

// This is a "POCO" (Plain Old C# Object) — it just holds data.
// The [DataAnnotations] attributes below do two jobs at once:
//   1. Server-side validation (ModelState.IsValid in the controller)
//   2. Automatic client-side validation hints rendered by the Razor
//      tag helpers in the views (asp-validation-for etc.)
public class TaskItem
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter a title.")]
    [StringLength(100, ErrorMessage = "Title can't be longer than 100 characters.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Description can't be longer than 500 characters.")]
    public string? Description { get; set; }

    public bool IsComplete { get; set; }

    [DataType(DataType.Date)]
    public DateTime? DueDate { get; set; }
}
