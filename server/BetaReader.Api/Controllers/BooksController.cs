using System.Security.Claims;
using BetaReader.Application.Books;
using BetaReader.Domain.Books;
using BetaReader.Infrastructure.Identity;
using BetaReader.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BetaReader.Api.Controllers;

[ApiController]
[Route("api/books")]
public sealed class BooksController(BetaReaderDbContext dbContext) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<BookSummaryResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<BookSummaryResponse>>> GetCatalogAsync(
        CancellationToken cancellationToken)
    {
        var books = await dbContext.Books
            .AsNoTracking()
            .Where(book => book.Status == BookStatus.AcceptingReaders)
            .OrderByDescending(book => book.CreatedAtUtc)
            .Select(book => new BookSummaryResponse(
                book.Id,
                book.Title,
                book.Description,
                book.Genre,
                book.Status.ToString(),
                book.AuthorUserId,
                book.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        return Ok(books);
    }

    [HttpGet("{bookId:guid}")]
    [ProducesResponseType<BookSummaryResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookSummaryResponse>> GetByIdAsync(
        Guid bookId,
        CancellationToken cancellationToken)
    {
        var book = await dbContext.Books
            .AsNoTracking()
            .Where(book => book.Id == bookId && book.Status == BookStatus.AcceptingReaders)
            .Select(book => new BookSummaryResponse(
                book.Id,
                book.Title,
                book.Description,
                book.Genre,
                book.Status.ToString(),
                book.AuthorUserId,
                book.CreatedAtUtc))
            .SingleOrDefaultAsync(cancellationToken);

        return book is null ? NotFound() : Ok(book);
    }

    [Authorize(Roles = ApplicationRoles.Author + "," + ApplicationRoles.Administrator)]
    [HttpPost("/api/author/books")]
    [ProducesResponseType<BookSummaryResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<BookSummaryResponse>> CreateAsync(
        CreateBookRequest request,
        CancellationToken cancellationToken)
    {
        var authorUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(authorUserId, out var authorId))
        {
            return Unauthorized();
        }

        var now = DateTime.UtcNow;
        var book = new Book
        {
            Id = Guid.NewGuid(),
            AuthorUserId = authorId,
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Genre = string.IsNullOrWhiteSpace(request.Genre) ? null : request.Genre.Trim(),
            Status = request.AcceptingReaders
                ? BookStatus.AcceptingReaders
                : BookStatus.Draft,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        dbContext.Books.Add(book);
        await dbContext.SaveChangesAsync(cancellationToken);

        var response = ToResponse(book);
        return Created($"/api/books/{book.Id}", response);
    }

    private static BookSummaryResponse ToResponse(Book book) =>
        new(
            book.Id,
            book.Title,
            book.Description,
            book.Genre,
            book.Status.ToString(),
            book.AuthorUserId,
            book.CreatedAtUtc);
}
