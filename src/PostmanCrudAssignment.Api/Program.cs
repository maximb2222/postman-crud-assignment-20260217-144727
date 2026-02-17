using PostmanCrudAssignment.Api.Books;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();
builder.Services.AddSingleton<IBookStore, InMemoryBookStore>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/api/books", (int? userId, IBookStore store) =>
{
    return Results.Ok(store.GetAll(userId));
})
.WithName("GetBooks");

app.MapGet("/api/books/{id:int}", (int id, IBookStore store) =>
{
    var item = store.GetById(id);
    return item is null
        ? Results.NotFound(new { message = $"Book with id '{id}' was not found." })
        : Results.Ok(item);
})
.WithName("GetBookById");

app.MapPost("/api/books", (CreateBookRequest request, IBookStore store) =>
{
    var created = store.Create(request);
    return Results.Created($"/api/books/{created.Id}", created);
})
.WithName("CreateBook");

app.MapPut("/api/books/{id:int}", (int id, UpdateBookRequest request, IBookStore store) =>
{
    var updated = store.Update(id, request);
    return updated is null
        ? Results.NotFound(new { message = $"Book with id '{id}' was not found." })
        : Results.Ok(updated);
})
.WithName("UpdateBook");

app.MapDelete("/api/books/{id:int}", (int id, IBookStore store) =>
{
    var deleted = store.Delete(id);
    return deleted
        ? Results.NoContent()
        : Results.NotFound(new { message = $"Book with id '{id}' was not found." });
})
.WithName("DeleteBook");

app.Run();
