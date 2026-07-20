# TaskManagerApp — ASP.NET Core MVC (.NET 8) Starter

A small, self-contained To-Do list web app built with ASP.NET Core MVC.
No database setup required — it runs immediately after you install the
.NET SDK. This README explains every part of the project so you can use
it as a learning reference or a starting point for your own app.

---

## 1. Prerequisites

You need the **.NET 8 SDK** installed (not just the runtime, since you'll
be building the project).

- Download: https://dotnet.microsoft.com/download/dotnet/8.0
- Check it's installed by running:
  ```bash
  dotnet --version
  ```
  You should see something like `8.0.x`.

Any editor works, but these give you the best experience:
- **Visual Studio 2022** (Windows/Mac) — has a built-in project runner and debugger.
- **Visual Studio Code** with the "C# Dev Kit" extension.
- **JetBrains Rider**.

---

## 2. Running the project

1. Unzip this project and open a terminal in the `TaskManagerApp` folder
   (the one containing `TaskManagerApp.csproj`).
2. Restore dependencies (downloads NuGet packages referenced by the project):
   ```bash
   dotnet restore
   ```
3. Run the app:
   ```bash
   dotnet run
   ```
4. You'll see console output like:
   ```
   Now listening on: http://localhost:5164
   ```
   Open that URL in your browser. (If you use `dotnet watch run` instead
   of `dotnet run`, the app automatically rebuilds and refreshes your
   browser whenever you save a file — very useful while developing.)

If you're using Visual Studio, just open `TaskManagerApp.csproj` (or
create a solution around it) and press **F5** to run with debugging.

---

## 3. What this app does

It's a simple To-Do list:
- View all tasks at `/Tasks`
- Create a new task
- Edit an existing task (including marking it complete)
- Delete a task (with a confirmation step)
- Toggle "complete" directly from the list with one click

Data is stored **in memory** (in a C# list inside the running process),
not in a database. This means:
- ✅ Zero setup — no connection strings, no database server needed.
- ⚠️ Data resets every time you stop and restart the app.

See section 7 below for how to upgrade to a real database.

---

## 4. Project structure, explained

```
TaskManagerApp/
├── TaskManagerApp.csproj      # Project file: target framework, package refs
├── Program.cs                 # App startup: services + HTTP pipeline
├── appsettings.json            # App configuration (logging, etc.)
├── appsettings.Development.json
├── Properties/
│   └── launchSettings.json     # Local dev server ports/profiles
├── Models/
│   ├── TaskItem.cs             # The data shape for a task + validation rules
│   └── ErrorViewModel.cs       # Used by the generic error page
├── Services/
│   ├── ITaskService.cs         # Interface describing "what a task store can do"
│   └── InMemoryTaskService.cs  # The actual in-memory implementation
├── Controllers/
│   ├── HomeController.cs       # Handles "/" and the error page
│   └── TasksController.cs      # Handles all /Tasks/* routes (CRUD)
├── Views/
│   ├── _ViewImports.cshtml     # Shared @using statements for all views
│   ├── _ViewStart.cshtml       # Tells every view to use _Layout.cshtml
│   ├── Shared/
│   │   ├── _Layout.cshtml      # The HTML shell (nav bar, footer) — wraps every page
│   │   └── Error.cshtml        # Generic error page
│   ├── Home/
│   │   ├── Index.cshtml        # Landing page
│   │   └── Privacy.cshtml
│   └── Tasks/
│       ├── Index.cshtml        # Task list table
│       ├── Create.cshtml       # "New task" form
│       ├── Edit.cshtml         # "Edit task" form
│       └── Delete.cshtml       # Delete confirmation page
└── wwwroot/
    ├── css/site.css             # All styling
    └── js/site.js               # Placeholder for custom JS
```

### The MVC pattern, in one paragraph

A browser requests a URL like `/Tasks/Edit/3`. ASP.NET Core's **routing**
middleware (configured in `Program.cs`) maps that to
`TasksController.Edit(3)`. The **Controller** action fetches data from a
**Service** (`ITaskService`), which returns a **Model** (`TaskItem`). The
controller passes that model to a **View** (`Views/Tasks/Edit.cshtml`),
which is a Razor template that mixes HTML with C# to produce the final
HTML page sent back to the browser.

### Why is there an `ITaskService` interface *and* an `InMemoryTaskService` class?

This is **dependency injection** — one of the most important patterns in
ASP.NET Core. The controller depends on the *interface*
(`ITaskService`), not the concrete class. In `Program.cs`, we tell the
app: "whenever something asks for an `ITaskService`, give it an
`InMemoryTaskService`":

```csharp
builder.Services.AddSingleton<ITaskService, InMemoryTaskService>();
```

The benefit: if you later want to switch to a real database, you write a
new class (e.g. `SqlTaskService`) that implements `ITaskService`, change
that one line in `Program.cs`, and **nothing else in the app needs to
change** — not the controller, not the views.

### Why do form posts have `[ValidateAntiForgeryToken]`?

This protects against Cross-Site Request Forgery (CSRF) attacks, where a
malicious site tries to submit a form to your app on a logged-in user's
behalf. ASP.NET Core's `<form asp-action="...">` tag helper automatically
embeds a hidden security token in the form; the `[ValidateAntiForgeryToken]`
attribute on the controller action checks that token matches before
processing the request. Always keep this pair together on POST actions.

### Why does validation happen in `Models/TaskItem.cs`?

The `[Required]`, `[StringLength]` etc. attributes are **Data Annotations**.
Putting validation rules directly on the model means:
- The controller can check `ModelState.IsValid` in one line.
- The Razor views can automatically render matching error messages via
  `<span asp-validation-for="Title">`.

This project only enables **server-side** validation (it works even
with JavaScript disabled). If you want live, no-page-reload client-side
validation too, see section 7.

---

## 5. Making changes

- **Add a new page to Tasks**: add an action method to `TasksController.cs`,
  then create a matching `.cshtml` file in `Views/Tasks/` with the same name
  as the action.
- **Add a new field to a task** (e.g. `Priority`): add a property to
  `Models/TaskItem.cs`, then add corresponding `<input asp-for="Priority">`
  elements to `Create.cshtml` and `Edit.cshtml`, and a `<td>@task.Priority</td>`
  to `Index.cshtml`.
- **Change the styling**: everything is in `wwwroot/css/site.css` — plain CSS,
  no build step required.
- **Add a whole new feature** (e.g. "Projects" that group tasks): copy the
  pattern used for Tasks — a model, a service interface + implementation,
  a controller, and a `Views/Projects/` folder — then register the new
  service in `Program.cs`.

---

## 6. Common commands

| Command | What it does |
|---|---|
| `dotnet run` | Builds and runs the app |
| `dotnet watch run` | Runs the app and auto-reloads on file changes |
| `dotnet build` | Compiles without running |
| `dotnet publish -c Release -o ./publish` | Produces a deployable build |
| `dotnet add package <PackageName>` | Adds a NuGet package to the project |

---

## 7. Suggested next steps

- **Add a real database** with Entity Framework Core:
  ```bash
  dotnet add package Microsoft.EntityFrameworkCore.Sqlite
  dotnet add package Microsoft.EntityFrameworkCore.Design
  ```
  Then create a `TaskDbContext : DbContext`, add a new
  `EfTaskService : ITaskService` that uses it instead of the in-memory
  dictionary, and swap the registration in `Program.cs` from
  `AddSingleton<ITaskService, InMemoryTaskService>()` to
  `AddScoped<ITaskService, EfTaskService>()`.
- **Add authentication** (so each user only sees their own tasks) using
  ASP.NET Core Identity.
- **Enable client-side (jQuery) validation** for instant, no-reload form
  feedback by adding the `jquery-validation` / `jquery-validation-unobtrusive`
  npm or libman packages and referencing them, plus a
  `_ValidationScriptsPartial.cshtml`, in the Create/Edit views.
- **Deploy** to Azure App Service, a Linux VM, or a Docker container —
  `dotnet publish` produces the files you need for any of these.

---

## 8. Troubleshooting

- **"dotnet: command not found"** → the .NET SDK isn't installed or isn't
  on your PATH. Reinstall from the link in section 1 and restart your terminal.
- **Port already in use** → edit `Properties/launchSettings.json` and
  change the port numbers.
- **Changes not showing up** → make sure you're running `dotnet watch run`,
  or stop and restart `dotnet run` after editing `.cs` files (Razor `.cshtml`
  view changes usually reload without a restart).
# TaskManagerApp-dotnet-project
