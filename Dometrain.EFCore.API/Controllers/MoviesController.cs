using Dometrain.EFCore.API.Data;
using Dometrain.EFCore.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Dometrain.EFCore.API.Controllers;

[ApiController]
[Route("[controller]")]
public class MoviesController : Controller
{
    private readonly MoviesContext _context;
    public MoviesController(MoviesContext context)
    {
        _context = context;
    }
    
    [HttpGet]
    [ProducesResponseType(typeof(List<Movie>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _context.Movies.ToListAsync());
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Movie), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get([FromRoute] int id)
    {
        // first throws an exception if not found
        // var movie = await _context.Movies.AsNoTracking().FirstAsync(m => m.Id == id);
        // firstordefault returns null if not found, that's what (OrDefault) means
        //var movie = await _context.Movies.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
        // single throws an exception if not found or if more than one found
        //var movie = await _context.Movies.AsNoTracking().SingleOrDefaultAsync(m => m.Id == id);
        // findasync works only with primary keys, and is in memory if already queried
        // there's no roundtrip to the database, so it's more efficient, but it could serve stale data
        var movie = await _context.Movies.FindAsync(id);
        return movie is null ? NotFound() : Ok(movie);
    }
    
    [HttpGet("year/{year:int}")]
    [ProducesResponseType(typeof(List<Movie>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByYear([FromRoute] int year)
    {
        var movies = _context.Movies
            .AsNoTracking()
            .Where(m => m.ReleaseDate.Year == year);
        
        List<MovieTitleOnly> result = await movies
            .Select(m => new MovieTitleOnly { Id = m.Id, Title = m.Title })
            .ToListAsync();
        
        return Ok(result);
    }
    
    [HttpPost]
    [ProducesResponseType(typeof(Movie), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] Movie movie)
    {
        await _context.Movies.AddAsync(movie);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = movie.Id }, movie);
    }
    
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(Movie), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] Movie movie)
    {
        var existingMovie = await _context.Movies.FindAsync(id);
        if (existingMovie is null)
        {
            return NotFound();
        }
        existingMovie.Title = movie.Title;
        existingMovie.Synopsis = movie.Synopsis;
        existingMovie.ReleaseDate = movie.ReleaseDate;
        await _context.SaveChangesAsync();
        return Ok(existingMovie);
    }
    
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remove([FromRoute] int id)
    {
        var existingMovie = await _context.Movies.FindAsync(id);
        if (existingMovie is null)
        {
            return NotFound();
        }
        // _context.Movies.Remove(existingMovie);
        // it is also possible to not do it directly over the Movies DbSet, EF figures it out
        // by using the context
        _context.Remove(existingMovie);
        await _context.SaveChangesAsync();
        return Ok();
    }
}