using System.ComponentModel.DataAnnotations;

namespace Avaliacao.Siemens.API.Dtos.Authors;

public class AuthorCreateDto
{
    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;
}
