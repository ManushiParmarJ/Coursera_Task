using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApi.Models;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly UserContext _context;

    public UsersController(UserContext context) => _context = context;

    // GET: api/users
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserDTO>>> GetUsers()
        => await _context.Users.Select(x => ItemToDTO(x)).ToListAsync();

    // GET: api/users/1
    [HttpGet("{id}")]
    public async Task<ActionResult<UserDTO>> GetUser(long id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return NotFound();
        return ItemToDTO(user);
    }

    // POST: api/users
    [HttpPost]
    public async Task<ActionResult<UserDTO>> PostUser(UserDTO dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var user = new User
        {
            Name = dto.Name,
            Email = dto.Email,
            Age = dto.Age
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, ItemToDTO(user));
    }

    // PUT: api/users/1
    [HttpPut("{id}")]
    public async Task<IActionResult> PutUser(long id, UserDTO dto)
    {
        if (id != dto.Id) return BadRequest();

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var user = await _context.Users.FindAsync(id);
        if (user == null) return NotFound();

        user.Name = dto.Name;
        user.Email = dto.Email;
        user.Age = dto.Age;

        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
            when (!_context.Users.Any(e => e.Id == id))
        { return NotFound(); }

        return NoContent();
    }

    // DELETE: api/users/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(long id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return NotFound();
        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private static UserDTO ItemToDTO(User user) =>
        new() { Id = user.Id, Name = user.Name, Email = user.Email, Age = user.Age };
}