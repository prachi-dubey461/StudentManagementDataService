using Microsoft.Extensions.Caching.Memory;
using StudentManagementDataService.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMemoryCache();
builder.Services.AddSingleton<StudentRepository>();

var app = builder.Build();

app.MapGet("/", () => Results.Ok(new
{
    message = "Student Management Data Service API",
    endpoints = new[]
    {
        "GET /api/students",
        "GET /api/students/disconnected",
        "GET /api/students/{id}",
        "POST /api/students",
        "PUT /api/students/{id}",
        "DELETE /api/students/{id}",
        "POST /api/students/{id}/assign-course"
    }
}));

app.MapGet("/api/students", async (StudentRepository repository, IMemoryCache cache) =>
{
    const string cacheKey = "students_all";
    if (cache.TryGetValue(cacheKey, out List<Student>? cached) && cached is not null)
        return Results.Ok(cached);

    var students = await repository.GetAllAsync();
    cache.Set(cacheKey, students, TimeSpan.FromMinutes(
        app.Configuration.GetValue<int?>("CacheSettings:ExpirationMinutes") ?? 5));
    return Results.Ok(students);
});

app.MapGet("/api/students/disconnected", async (StudentRepository repository) =>
    Results.Ok(await repository.GetAllDisconnectedAsync()));

app.MapGet("/api/students/{id:int}", async (int id, StudentRepository repository) =>
{
    var student = await repository.GetByIdAsync(id);
    return student is null ? Results.NotFound(new { message = "Student not found." }) : Results.Ok(student);
});

app.MapPost("/api/students", async (StudentInput input, StudentRepository repository, IMemoryCache cache) =>
{
    if (string.IsNullOrWhiteSpace(input.Name) || string.IsNullOrWhiteSpace(input.Course))
        return Results.BadRequest(new { message = "Name and Course are required." });

    var id = await repository.CreateAsync(input);
    cache.Remove("students_all");
    return Results.Created($"/api/students/{id}", new { id, message = "Student created." });
});

app.MapPut("/api/students/{id:int}", async (int id, StudentInput input, StudentRepository repository, IMemoryCache cache) =>
{
    var updated = await repository.UpdateAsync(id, input);
    cache.Remove("students_all");
    return updated ? Results.Ok(new { message = "Student updated." }) : Results.NotFound(new { message = "Student not found." });
});

app.MapDelete("/api/students/{id:int}", async (int id, StudentRepository repository, IMemoryCache cache) =>
{
    var deleted = await repository.DeleteAsync(id);
    cache.Remove("students_all");
    return deleted ? Results.Ok(new { message = "Student deleted." }) : Results.NotFound(new { message = "Student not found." });
});

app.MapPost("/api/students/{id:int}/assign-course", async (int id, CourseAssignment input, StudentRepository repository, IMemoryCache cache) =>
{
    var success = await repository.AssignCourseAsync(id, input.Course);
    cache.Remove("students_all");
    return success ? Results.Ok(new { message = "Course assignment completed." }) : Results.NotFound(new { message = "Student not found." });
});

app.Run();

public record Student(int StudentId, string Name, string Course, int Age);
public record StudentInput(string Name, string Course, int Age);
public record CourseAssignment(string Course);
