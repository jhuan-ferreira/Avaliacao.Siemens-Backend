using Avaliacao.Siemens.API.Dtos.Authors;
using Avaliacao.Siemens.API.ViewModels;

namespace Avaliacao.Siemens.API.Services.Interfaces;

public interface IAuthorService
{
    Task<IEnumerable<AuthorViewModel>> GetAllAsync();
    Task<AuthorViewModel?> GetByIdAsync(Guid id);
    Task<ServiceResult<AuthorViewModel>> CreateAsync(AuthorCreateDto dto);
    Task<ServiceResult<AuthorViewModel>> UpdateAsync(Guid id, AuthorUpdateDto dto);
    Task<ServiceResult<bool>> DeleteAsync(Guid id);
}
