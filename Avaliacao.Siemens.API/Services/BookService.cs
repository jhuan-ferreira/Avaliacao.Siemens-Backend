using Avaliacao.Siemens.API.Data;
using Avaliacao.Siemens.API.Dtos.Books;
using Avaliacao.Siemens.API.Entities;
using Avaliacao.Siemens.API.Services.Interfaces;
using Avaliacao.Siemens.API.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Avaliacao.Siemens.API.Services;

public class BookService : IBookService
{
    private readonly AvaliacaoContext _context;

    public BookService(AvaliacaoContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<BookViewModel>> GetAllAsync()
    {
        return await _context.Books
            .AsNoTracking()
            .Include(b => b.Genre)
            .Include(b => b.Author)
            .OrderBy(b => b.Title)
            .Select(b => new BookViewModel(
                b.Id,
                b.Title,
                b.PublishedOn,
                b.GenreId,
                b.Genre != null ? b.Genre.Name : string.Empty,
                b.AuthorId,
                b.Author != null ? b.Author.Name : string.Empty))
            .ToListAsync();
    }

    public async Task<BookViewModel?> GetByIdAsync(Guid id)
    {
        return await _context.Books
            .AsNoTracking()
            .Include(b => b.Genre)
            .Include(b => b.Author)
            .Where(b => b.Id == id)
            .Select(b => new BookViewModel(
                b.Id,
                b.Title,
                b.PublishedOn,
                b.GenreId,
                b.Genre != null ? b.Genre.Name : string.Empty,
                b.AuthorId,
                b.Author != null ? b.Author.Name : string.Empty))
            .FirstOrDefaultAsync();
    }

    public async Task<ServiceResult<BookViewModel>> CreateAsync(BookCreateDto dto)
    {
        var validation = await ValidateReferences(dto.AuthorId, dto.GenreId);
        if (!validation.Success)
        {
            return ServiceResult<BookViewModel>.Validation(validation.Message);
        }

        var book = new Book
        {
            Id = Guid.NewGuid(),
            Title = dto.Title.Trim(),
            PublishedOn = dto.PublishedOn?.Date,
            AuthorId = dto.AuthorId,
            GenreId = dto.GenreId
        };

        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        return await BuildViewModelResult(book.Id);
    }

    public async Task<ServiceResult<BookViewModel>> UpdateAsync(Guid id, BookUpdateDto dto)
    {
        var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
        if (book is null)
        {
            return ServiceResult<BookViewModel>.NotFound("Livro não encontrado.");
        }

        var validation = await ValidateReferences(dto.AuthorId, dto.GenreId);
        if (!validation.Success)
        {
            return ServiceResult<BookViewModel>.Validation(validation.Message);
        }

        book.Title = dto.Title.Trim();
        book.PublishedOn = dto.PublishedOn?.Date;
        book.GenreId = dto.GenreId;
        book.AuthorId = dto.AuthorId;

        await _context.SaveChangesAsync();

        return await BuildViewModelResult(book.Id);
    }

    public async Task<ServiceResult<bool>> DeleteAsync(Guid id)
    {
        var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
        if (book is null)
        {
            return ServiceResult<bool>.NotFound("Livro não encontrado.");
        }

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();

        return ServiceResult<bool>.Ok(true);
    }

    private async Task<ServiceResult<BookViewModel>> BuildViewModelResult(Guid id)
    {
        var viewModel = await GetByIdAsync(id);
        if (viewModel is null)
        {
            return ServiceResult<BookViewModel>.NotFound("Livro não encontrado após salvar.");
        }

        return ServiceResult<BookViewModel>.Ok(viewModel);
    }

    private async Task<ServiceResult<bool>> ValidateReferences(Guid authorId, Guid genreId)
    {
        var authorExists = await _context.Authors.AnyAsync(a => a.Id == authorId);
        if (!authorExists)
        {
            return ServiceResult<bool>.Validation("Autor informado não existe.");
        }

        var genreExists = await _context.Genres.AnyAsync(g => g.Id == genreId);
        if (!genreExists)
        {
            return ServiceResult<bool>.Validation("Gênero informado não existe.");
        }

        return ServiceResult<bool>.Ok(true);
    }
}
