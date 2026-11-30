using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieAPI.Models;
using MovieAPI.Data;
using MovieAPI.DTOs;
using MovieAPI.Mappings;

[Route("api/[controller]")]
[ApiController]
public class MoviesController : ControllerBase
{
    private readonly MovieContext _context;
    public MoviesController(MovieContext context)
    {
        _context = context;
    }

    // GET: api/Movie
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MovieDTO>>> GetMovie()
    {
        var movies = await _context.Movies.ToListAsync();

        var movieDTOs = movies.Select(MovieMapping.ToMovieDTO).ToList();

        return Ok(movieDTOs);
    }

    // GET: api/Movie/5
    [HttpGet("{id}")]
    public async Task<ActionResult<MovieDTO>> GetMovie(int id)
    {
        var movie = await _context.Movies.FindAsync(id);

        if (movie == null)
        {
            return NotFound();
        }

        var movieDTO = MovieMapping.ToMovieDTO(movie);

        return movieDTO;
    }

    // GET: api/movies/{id}/details
    [HttpGet("{id}/details")]
    public async Task<ActionResult<MovieDetailDTO>> GetMovieDetails(int id)
    {
        var movie = await _context.Movies
            .Include(m => m.MovieDetails)
            .Include(m => m.Actors)
            .Include(m => m.Reviews).FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null)
        {
            return NotFound();
        }



        var movieDetailDTO = MovieMapping.ToMovieDetailDTO(movie);


        return movieDetailDTO;
    }



    // PUT: api/Movie/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMovie(int id, MovieUpdateDTO movieUpdateDTO)
    {

        var movie = await _context.Movies.Include(m => m.MovieDetails).FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null)
        {
            return NotFound();
        }

        MovieMapping.UpdateEntity(movie, movieUpdateDTO);


        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!MovieExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/Movie
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<MovieDTO>> PostMovie(MovieCreateDTO movieCreateDTO)
    {

        Movie movie = MovieMapping.ToEntity(movieCreateDTO);

        _context.Movies.Add(movie);

        await _context.SaveChangesAsync();

        MovieDTO movieDTO = MovieMapping.ToMovieDTO(movie);

        return CreatedAtAction("GetMovie", new { id = movie.Id }, movieDTO);
    }

    // DELETE: api/Movie/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie == null)
        {
            return NotFound();
        }

        _context.Movies.Remove(movie);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool MovieExists(int? id)
    {
        return _context.Movies.Any(e => e.Id == id);
    }
}
