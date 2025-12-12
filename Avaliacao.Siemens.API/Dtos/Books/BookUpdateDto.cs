using System.ComponentModel.DataAnnotations;

namespace Avaliacao.Siemens.API.Dtos.Books;

public class BookUpdateDto
{
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    public DateTime? PublishedOn { get; set; }

    [Required]
    public Guid GenreId { get; set; }

    [Required]
    public Guid AuthorId { get; set; }
}
