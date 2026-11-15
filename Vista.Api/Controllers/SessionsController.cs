using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vista.Api.Data;
using Vista.Api.Dtos;

[Route("api/[controller]")]
[ApiController]
public class SessionsController : ControllerBase
{
    private readonly TrainersDbContext _context;
    public SessionsController(TrainersDbContext context)
    {
        _context = context;
    }

    // GET: api/Session
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Session>>> GetSession()
    {
        return await _context.Sessions.ToListAsync();
    }

    // GET: api/Session/5
    [HttpGet("{sessionid}")]
    public async Task<ActionResult<Session>> GetSession(int sessionid)
    {
        var session = await _context.Sessions.FindAsync(sessionid);

        if (session == null)
        {
            return NotFound();
        }

        return session;
    }

    // GET: api/ GetFreeSessions?date=yyyy-mm-dd&category=aa 
    // Gets a list of sessions that are not booked for a specified date and category 
    [HttpGet("GetFreeSessions")]
    public async Task<ActionResult<IEnumerable<SessionFreeSlotDto>>> GetFreeSessions(
                                    DateTime date, string category)
    {

        var sessions = await _context.Sessions
            .Where(s => s.SessionDate == date
                   && s.BookingReference == null
                   && s.Trainer!.TrainerCategories != null
                   && s.Trainer.TrainerCategories
                         .Any(tr => tr.Category!.CategoryCode == category))
            .Select(s => new SessionFreeSlotDto
            {
                SessionId = s.SessionId,
                TrainerId = s.TrainerId,
                SessionDate = s.SessionDate,
                TrainerName = s.Trainer!.Name
            })
            .ToListAsync();

        return sessions;

    }

    // PUT: api/Session/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{sessionid}")]
    public async Task<IActionResult> PutSession(int? sessionid, Session session)
    {
        if (sessionid != session.SessionId)
        {
            return BadRequest();
        }

        _context.Entry(session).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!SessionExists(sessionid))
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

    // POST: api/AddSessionDate
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost("AddSessionDate")]
    public async Task<ActionResult<Session>> AddSessionDate(Session session)
    {
        _context.Sessions.Add(session);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetSession", new { sessionid = session.SessionId }, session);
    }

    // DELETE: api/Session/5
    [HttpDelete("{sessionid}")]
    public async Task<IActionResult> DeleteSession(int? sessionid)
    {
        var session = await _context.Sessions.FindAsync(sessionid);
        if (session == null)
        {
            return NotFound();
        }

        _context.Sessions.Remove(session);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool SessionExists(int? sessionid)
    {
        return _context.Sessions.Any(e => e.SessionId == sessionid);
    }
}
