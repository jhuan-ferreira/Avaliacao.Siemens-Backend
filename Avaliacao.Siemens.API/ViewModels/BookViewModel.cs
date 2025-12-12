namespace Avaliacao.Siemens.API.ViewModels;

public record BookViewModel(
    Guid Id,
    string Title,
    DateTime? PublishedOn,
    Guid GenreId,
    string GenreName,
    Guid AuthorId,
    string AuthorName);
