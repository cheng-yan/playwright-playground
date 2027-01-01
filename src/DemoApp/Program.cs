// A small site to practise on. The tests start it themselves (see TestApp.cs).
// To click around by hand: dotnet run --project src/DemoApp
using System.Collections.Concurrent;
using System.Net.WebSockets;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var todos = new ConcurrentDictionary<int, Todo>();
var sessions = new ConcurrentDictionary<string, string>();
var nextId = 0;

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseWebSockets();

// --- Todos API -------------------------------------------------------------
app.MapGet("/api/todos", () => todos.Values.OrderBy(t => t.Id));

app.MapGet("/api/todos/{id:int}", (int id) =>
    todos.TryGetValue(id, out var todo) ? Results.Ok(todo) : Results.NotFound());

app.MapPost("/api/todos", (NewTodo body) =>
{
    if (string.IsNullOrWhiteSpace(body.Title))
        return Results.BadRequest(new { error = "Title is required" });

    var todo = new Todo(Interlocked.Increment(ref nextId), body.Title, false);
    todos[todo.Id] = todo;
    return Results.Created($"/api/todos/{todo.Id}", todo);
});

app.MapDelete("/api/todos/{id:int}", (int id) =>
    todos.TryRemove(id, out _) ? Results.NoContent() : Results.NotFound());

// --- Cookie login ----------------------------------------------------------
app.MapPost("/api/login", (Login body, HttpContext http) =>
{
    if (body is not { Username: "demo", Password: "demo123" })
        return Results.Json(new { error = "Wrong username or password" }, statusCode: 401);

    var session = Guid.NewGuid().ToString("N");
    sessions[session] = body.Username;
    http.Response.Cookies.Append("session", session, new() { HttpOnly = true, SameSite = SameSiteMode.Lax });
    return Results.Ok(new { user = body.Username });
});

app.MapGet("/api/me", (HttpContext http) =>
    http.Request.Cookies.TryGetValue("session", out var id) && sessions.TryGetValue(id, out var user)
        ? Results.Ok(new { user })
        : Results.Unauthorized());

// --- Download and WebSocket --------------------------------------------------
app.MapGet("/download/report", () =>
    Results.File("id,name\n1,Playwright\n"u8.ToArray(), "text/csv", "report.csv"));

app.Map("/ws", async (HttpContext http) =>
{
    if (!http.WebSockets.IsWebSocketRequest)
    {
        http.Response.StatusCode = 400;
        return;
    }

    using var socket = await http.WebSockets.AcceptWebSocketAsync();
    var buffer = new byte[1024];
    while (true)
    {
        var message = await socket.ReceiveAsync(buffer, http.RequestAborted);
        if (message.MessageType == WebSocketMessageType.Close) break;
        await socket.SendAsync(buffer.AsMemory(0, message.Count), message.MessageType, message.EndOfMessage, http.RequestAborted);
    }
});

app.Run();

record Todo(int Id, string Title, bool Done);
record NewTodo(string? Title);
record Login(string? Username, string? Password);

// Lets WebApplicationFactory<Program> in the test project find this app.
public partial class Program;
