using System.ComponentModel.DataAnnotations;

namespace Avaliacao.Siemens.API.Dtos.Genres;

public class GenreUpdateDto
{
    [Required]
    [StringLength(120)]
    public string Name { get; set; } = string.Empty;
}
