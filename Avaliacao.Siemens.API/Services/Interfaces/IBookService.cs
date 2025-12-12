using Avaliacao.Siemens.API.Dtos.Books;
using Avaliacao.Siemens.API.ViewModels;

namespace Avaliacao.Siemens.API.Services.Interfaces;

public interface IBookService
{
    Task<IEnumerable<BookViewModel>> GetAllAsync();
    Task<BookViewModel?> GetByIdAsync(Guid id);
    Task<ServiceResult<BookViewModel>> CreateAsync(BookCreateDto dto);
    Task<ServiceResult<BookViewModel>> UpdateAsync(Guid id, BookUpdateDto dto);
    Task<ServiceResult<bool>> DeleteAsync(Guid id);
}
