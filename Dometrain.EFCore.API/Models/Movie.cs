namespace Dometrain.EFCore.API.Models;

public class Movie
{
    public int Id { get; set; }
    public string? Title { get; set; }    
    public DateTime ReleaseDate { get; set; }
    public string? Synopsis { get; set; }
    
    public Genre Genre { get; set; }
    public int GenreId { get; set; }
}

public class MovieTitleOnly
{
    public int Id { get; set; }
    public string? Title { get; set; }
}