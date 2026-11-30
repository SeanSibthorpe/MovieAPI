using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieAPI.Data;
using MovieAPI.Mappings;
using MovieAPI.Models;
using MovieAPI.DTOs;

[Route("api/[controller]")]
[ApiController]
public class ActorsController : ControllerBase
{
    private readonly MovieContext _context;
    public ActorsController(MovieContext context)
    {
        _context = context;
    }

    // GET: api/Actor
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ActorDTO>>> GetActor()
    {
        var actors = await _context.Actors.ToListAsync();

        var actorDTOs = actors.Select(MovieMapping.ToActorDTO).ToList();

        return Ok(actorDTOs);

    }

    // GET: api/Actor/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ActorDTO>> GetActor(int id)
    {
        var actor = await _context.Actors.FindAsync(id);

        if (actor == null)
        {
            return NotFound();
        }
        
        return MovieMapping.ToActorDTO(actor);
    }

    // PUT: api/Actor/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutActor(int id, ActorCreateDTO actorCreateDTO)
    {

        var actor = await _context.Actors.FirstOrDefaultAsync(a => a.Id == id);
        if (actor == null)
        {
            return NotFound();
        }

        MovieMapping.UpdateEntity(actor, actorCreateDTO);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ActorExists(id))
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

    // POST: api/Actor
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<ActorDTO>> PostActor(ActorCreateDTO actorCreateDTO)
    {
        var actor = MovieMapping.ToEntity(actorCreateDTO);
        _context.Actors.Add(actor);
        await _context.SaveChangesAsync();
        var actorDTO = MovieMapping.ToActorDTO(actor);
        return CreatedAtAction("GetActor", new { id = actor.Id }, actorDTO);
    }

    // DELETE: api/Actor/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteActor(int id)
    {
        var actor = await _context.Actors.FindAsync(id);
        if (actor == null)
        {
            return NotFound();
        }

        _context.Actors.Remove(actor);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ActorExists(int? id)
    {
        return _context.Actors.Any(e => e.Id == id);
    }
}
