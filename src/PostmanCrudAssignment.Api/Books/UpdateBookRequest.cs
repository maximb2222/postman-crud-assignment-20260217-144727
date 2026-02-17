namespace PostmanCrudAssignment.Api.Books;

public sealed class UpdateBookRequest
{
    public string Title { get; set; } = string.Empty;

    public string Author { get; set; } = string.Empty;

    public int UserId { get; set; }
}
