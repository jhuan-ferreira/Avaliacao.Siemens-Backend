using Avaliacao.Siemens.API.Dtos.Genres;
using Avaliacao.Siemens.API.ViewModels;

namespace Avaliacao.Siemens.API.Services.Interfaces;

public interface IGenreService
{
    Task<IEnumerable<GenreViewModel>> GetAllAsync();
    Task<GenreViewModel?> GetByIdAsync(Guid id);
    Task<ServiceResult<GenreViewModel>> CreateAsync(GenreCreateDto dto);
    Task<ServiceResult<GenreViewModel>> UpdateAsync(Guid id, GenreUpdateDto dto);
    Task<ServiceResult<bool>> DeleteAsync(Guid id);
}
