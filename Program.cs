using TaskManagerApp.Services;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------
// 1. REGISTER SERVICES (Dependency Injection container)
// ---------------------------------------------------------------------
// Every service the app needs (controllers, business logic, data access)
// gets registered here BEFORE the app is built. ASP.NET Core will then
// "inject" these services into controllers automatically via their
// constructors.

// Adds support for MVC controllers + Razor views.
builder.Services.AddControllersWithViews();

// Our custom service that manages tasks in memory.
// AddSingleton = ONE shared instance for the entire app's lifetime.
// (In a real app with a database you'd typically use AddScoped instead
// and inject a DbContext — see README.md for guidance on that upgrade.)
builder.Services.AddSingleton<ITaskService, InMemoryTaskService>();

var app = builder.Build();

// ---------------------------------------------------------------------
// 2. CONFIGURE THE HTTP REQUEST PIPELINE (Middleware)
// ---------------------------------------------------------------------
// Middleware runs in the ORDER it's added, for every request.

if (!app.Environment.IsDevelopment())
{
    // Friendly error page + HSTS (forces HTTPS) in production only.
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();   // Redirects http:// requests to https://
app.UseStaticFiles();        // Serves files from wwwroot/ (css, js, images)

app.UseRouting();            // Figures out which controller/action matches the URL

app.UseAuthorization();      // Placeholder — no auth configured yet, but the
                              // pipeline slot is here for when you add it.

// Default route pattern: /{Controller}/{Action}/{id?}
// e.g. "/Tasks/Edit/3" -> TasksController.Edit(3)
// If nothing is specified in the URL, it defaults to Home/Index.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
