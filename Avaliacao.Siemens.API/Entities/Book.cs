namespace Avaliacao.Siemens.API.Entities;

public class Book
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime? PublishedOn { get; set; }

    public Guid GenreId { get; set; }
    public Genre? Genre { get; set; }

    public Guid AuthorId { get; set; }
    public Author? Author { get; set; }
}
