using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.Hosting;
using System.ComponentModel.DataAnnotations;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

builder.Services.Configure<JsonOptions>(o => o.SerializerOptions.PropertyNamingPolicy = null);

var app = builder.Build();
app.UseCors();

// In-memory store
var tasks = new List<TodoItem> {
    new TodoItem { Id = 1, Description = "Sample Task", IsCompleted = false }
};
int nextId = 2;

app.MapGet("/api/tasks", () => Results.Ok(tasks));

app.MapGet("/api/tasks/{id:int}", (int id) =>
{
    var t = tasks.FirstOrDefault(x => x.Id == id);
    return t is not null ? Results.Ok(t) : Results.NotFound();
});

app.MapPost("/api/tasks", (CreateTodoDto dto) =>
{
    var newTask = new TodoItem { Id = nextId++, Description = dto.Description, IsCompleted = false, CreatedAt = DateTime.UtcNow };
    tasks.Add(newTask);
    return Results.Created($"/api/tasks/{newTask.Id}", newTask);
});

app.MapPut("/api/tasks/{id:int}/toggle", (int id) =>
{
    var t = tasks.FirstOrDefault(x => x.Id == id);
    if (t == null) return Results.NotFound();
    t.IsCompleted = !t.IsCompleted;
    return Results.Ok(t);
});

app.MapDelete("/api/tasks/{id:int}", (int id) =>
{
    var t = tasks.FirstOrDefault(x => x.Id == id);
    if (t == null) return Results.NotFound();
    tasks.Remove(t);
    return Results.NoContent();
});

app.Run();

public class TodoItem
{
    public int Id { get; set; }
    [Required] public string Description { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateTodoDto
{
    [Required] public string Description { get; set; } = string.Empty;
}

