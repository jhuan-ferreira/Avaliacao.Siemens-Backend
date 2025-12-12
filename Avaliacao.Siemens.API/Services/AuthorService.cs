using Avaliacao.Siemens.API.Data;
using Avaliacao.Siemens.API.Dtos.Authors;
using Avaliacao.Siemens.API.Entities;
using Avaliacao.Siemens.API.Services.Interfaces;
using Avaliacao.Siemens.API.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Avaliacao.Siemens.API.Services;

public class AuthorService : IAuthorService
{
    private readonly AvaliacaoContext _context;

    public AuthorService(AvaliacaoContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<AuthorViewModel>> GetAllAsync()
    {
        return await _context.Authors
            .AsNoTracking()
            .OrderBy(a => a.Name)
            .Select(a => new AuthorViewModel(a.Id, a.Name))
            .ToListAsync();
    }

    public async Task<AuthorViewModel?> GetByIdAsync(Guid id)
    {
        return await _context.Authors
            .AsNoTracking()
            .Where(a => a.Id == id)
            .Select(a => new AuthorViewModel(a.Id, a.Name))
            .FirstOrDefaultAsync();
    }

    public async Task<ServiceResult<AuthorViewModel>> CreateAsync(AuthorCreateDto dto)
    {
        var normalizedName = dto.Name.Trim();
        var exists = await _context.Authors.AnyAsync(a => a.Name == normalizedName);
        if (exists)
        {
            return ServiceResult<AuthorViewModel>.Conflict("Autor já cadastrado.");
        }

        var author = new Author
        {
            Id = Guid.NewGuid(),
            Name = normalizedName
        };

        _context.Authors.Add(author);
        await _context.SaveChangesAsync();

        return ServiceResult<AuthorViewModel>.Ok(new AuthorViewModel(author.Id, author.Name));
    }

    public async Task<ServiceResult<AuthorViewModel>> UpdateAsync(Guid id, AuthorUpdateDto dto)
    {
        var author = await _context.Authors.FirstOrDefaultAsync(a => a.Id == id);
        if (author is null)
        {
            return ServiceResult<AuthorViewModel>.NotFound("Autor não encontrado.");
        }

        var normalizedName = dto.Name.Trim();
        var duplicated = await _context.Authors.AnyAsync(a => a.Name == normalizedName && a.Id != id);
        if (duplicated)
        {
            return ServiceResult<AuthorViewModel>.Conflict("Já existe outro autor com esse nome.");
        }

        author.Name = normalizedName;
        await _context.SaveChangesAsync();

        return ServiceResult<AuthorViewModel>.Ok(new AuthorViewModel(author.Id, author.Name));
    }

    public async Task<ServiceResult<bool>> DeleteAsync(Guid id)
    {
        var author = await _context.Authors.Include(a => a.Books).FirstOrDefaultAsync(a => a.Id == id);
        if (author is null)
        {
            return ServiceResult<bool>.NotFound("Autor não encontrado.");
        }

        if (author.Books.Any())
        {
            return ServiceResult<bool>.Conflict("Não é possível excluir um autor vinculado a livros.");
        }

        _context.Authors.Remove(author);
        await _context.SaveChangesAsync();

        return ServiceResult<bool>.Ok(true);
    }
}
