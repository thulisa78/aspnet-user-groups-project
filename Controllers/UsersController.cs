using Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _db;
    public UsersController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _db.Users
            .Include(u => u.UserGroups).ThenInclude(ug => ug.Group)
            .ToListAsync();
        return Ok(users);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var user = await _db.Users
            .Include(u => u.UserGroups).ThenInclude(ug => ug.Group)
            .FirstOrDefaultAsync(u => u.Id == id);
        if (user == null) return NotFound();
        return Ok(user);
    }

    public record CreateUserDto(string Username, int[]? GroupIds);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
    {
        var user = new User { Username = dto.Username };
        if (dto.GroupIds != null)
        {
            foreach (var gid in dto.GroupIds)
            {
                user.UserGroups.Add(new UserGroup { GroupId = gid });
            }
        }
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = user.Id }, user);
    }

    public record UpdateUserDto(int Id, string Username, int[]? GroupIds);

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateUserDto dto)
    {
        if (id != dto.Id) return BadRequest();
        var user = await _db.Users.Include(u => u.UserGroups).FirstOrDefaultAsync(u => u.Id == id);
        if (user == null) return NotFound();
        user.Username = dto.Username;
        // update groups: remove existing and add new
        user.UserGroups.Clear();
        if (dto.GroupIds != null)
        {
            foreach (var gid in dto.GroupIds)
                user.UserGroups.Add(new UserGroup { GroupId = gid, UserId = user.Id });
        }
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();
        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("count")]
    public async Task<IActionResult> Count()
    {
        var c = await _db.Users.CountAsync();
        return Ok(new { count = c });
    }

    [HttpGet("count/per-group")]
    public async Task<IActionResult> CountPerGroup()
    {
        var q = await _db.Groups
            .Select(g => new { g.Id, g.Name, UserCount = g.UserGroups.Count })
            .ToListAsync();
        return Ok(q);
    }
}
