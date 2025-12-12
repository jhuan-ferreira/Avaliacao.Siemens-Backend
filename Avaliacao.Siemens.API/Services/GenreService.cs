using Avaliacao.Siemens.API.Data;
using Avaliacao.Siemens.API.Dtos.Genres;
using Avaliacao.Siemens.API.Entities;
using Avaliacao.Siemens.API.Services.Interfaces;
using Avaliacao.Siemens.API.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Avaliacao.Siemens.API.Services;

public class GenreService : IGenreService
{
    private readonly AvaliacaoContext _context;

    public GenreService(AvaliacaoContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<GenreViewModel>> GetAllAsync()
    {
        return await _context.Genres
            .AsNoTracking()
            .OrderBy(g => g.Name)
            .Select(g => new GenreViewModel(g.Id, g.Name))
            .ToListAsync();
    }

    public async Task<GenreViewModel?> GetByIdAsync(Guid id)
    {
        return await _context.Genres
            .AsNoTracking()
            .Where(g => g.Id == id)
            .Select(g => new GenreViewModel(g.Id, g.Name))
            .FirstOrDefaultAsync();
    }

    public async Task<ServiceResult<GenreViewModel>> CreateAsync(GenreCreateDto dto)
    {
        var normalizedName = dto.Name.Trim();

        var exists = await _context.Genres.AnyAsync(g => g.Name == normalizedName);
        if (exists)
        {
            return ServiceResult<GenreViewModel>.Conflict("Gênero já cadastrado.");
        }

        var genre = new Genre
        {
            Id = Guid.NewGuid(),
            Name = normalizedName
        };

        _context.Genres.Add(genre);
        await _context.SaveChangesAsync();

        return ServiceResult<GenreViewModel>.Ok(new GenreViewModel(genre.Id, genre.Name));
    }

    public async Task<ServiceResult<GenreViewModel>> UpdateAsync(Guid id, GenreUpdateDto dto)
    {
        var genre = await _context.Genres.FirstOrDefaultAsync(g => g.Id == id);
        if (genre is null)
        {
            return ServiceResult<GenreViewModel>.NotFound("Gênero não encontrado.");
        }

        var normalizedName = dto.Name.Trim();
        var duplicated = await _context.Genres.AnyAsync(g => g.Name == normalizedName && g.Id != id);
        if (duplicated)
        {
            return ServiceResult<GenreViewModel>.Conflict("Já existe outro gênero com esse nome.");
        }

        genre.Name = normalizedName;
        await _context.SaveChangesAsync();

        return ServiceResult<GenreViewModel>.Ok(new GenreViewModel(genre.Id, genre.Name));
    }

    public async Task<ServiceResult<bool>> DeleteAsync(Guid id)
    {
        var genre = await _context.Genres.Include(g => g.Books).FirstOrDefaultAsync(g => g.Id == id);
        if (genre is null)
        {
            return ServiceResult<bool>.NotFound("Gênero não encontrado.");
        }

        if (genre.Books.Any())
        {
            return ServiceResult<bool>.Conflict("Não é possível excluir um gênero vinculado a livros.");
        }

        _context.Genres.Remove(genre);
        await _context.SaveChangesAsync();

        return ServiceResult<bool>.Ok(true);
    }
}
