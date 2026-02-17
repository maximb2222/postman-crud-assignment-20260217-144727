using System.Collections.Concurrent;
using System.Threading;

namespace PostmanCrudAssignment.Api.Books;

public sealed class InMemoryBookStore : IBookStore
{
    private readonly ConcurrentDictionary<int, BookItem> _books = new();
    private int _nextId;

    public InMemoryBookStore()
    {
        Create(new CreateBookRequest
        {
            Title = "Seed Book 1",
            Author = "System",
            UserId = 1001,
        });

        Create(new CreateBookRequest
        {
            Title = "Seed Book 2",
            Author = "System",
            UserId = 1002,
        });
    }

    public IReadOnlyCollection<BookItem> GetAll(int? userId)
    {
        IEnumerable<BookItem> query = _books.Values.OrderBy(x => x.Id);
        if (userId is not null)
        {
            query = query.Where(x => x.UserId == userId.Value);
        }

        return query.ToList();
    }

    public BookItem? GetById(int id)
    {
        _books.TryGetValue(id, out var item);
        return item;
    }

    public BookItem Create(CreateBookRequest request)
    {
        var title = string.IsNullOrWhiteSpace(request.Title) ? "Untitled" : request.Title.Trim();
        var author = string.IsNullOrWhiteSpace(request.Author) ? "Unknown" : request.Author.Trim();
        var userId = request.UserId <= 0 ? 1 : request.UserId;

        var now = DateTime.UtcNow;
        var id = Interlocked.Increment(ref _nextId);
        var item = new BookItem
        {
            Id = id,
            Title = title,
            Author = author,
            UserId = userId,
            CreatedAt = now,
            UpdatedAt = now,
        };

        _books[id] = item;
        return item;
    }

    public BookItem? Update(int id, UpdateBookRequest request)
    {
        if (!_books.TryGetValue(id, out var item))
        {
            return null;
        }

        item.Title = string.IsNullOrWhiteSpace(request.Title) ? item.Title : request.Title.Trim();
        item.Author = string.IsNullOrWhiteSpace(request.Author) ? item.Author : request.Author.Trim();
        if (request.UserId > 0)
        {
            item.UserId = request.UserId;
        }

        item.UpdatedAt = DateTime.UtcNow;
        return item;
    }

    public bool Delete(int id)
    {
        return _books.TryRemove(id, out _);
    }
}
