using Microsoft.AspNetCore.Mvc;
using FinalProjectWebApi.Models;

namespace FinalProjectWebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private static readonly List<User> Users = new()
    {
        new User { Id = 1, Name = "Alice", Email = "alice@example.com" },
        new User { Id = 2, Name = "Bob", Email = "bob@example.com" }
    };

    [HttpGet]
    public ActionResult<IEnumerable<User>> GetAll()
    {
        return Ok(Users);
    }

    [HttpGet("{id:int}")]
    public ActionResult<User> GetById(int id)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);
        if (user is null)
            return NotFound();

        return Ok(user);
    }

    [HttpPost]
    public ActionResult<User> Create([FromBody] User newUser)
    {
        if (newUser is null)
            return BadRequest();

        if (Users.Any(u => string.Equals(u.Email, newUser.Email, StringComparison.OrdinalIgnoreCase)))
            ModelState.AddModelError("Email", "A user with this email address already exists.");

        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var nextId = Users.Any() ? Users.Max(u => u.Id) + 1 : 1;
        newUser.Id = nextId;
        Users.Add(newUser);

        return CreatedAtAction(nameof(GetById), new { id = newUser.Id }, newUser);
    }

    [HttpPut("{id:int}")]
    public ActionResult Update(int id, [FromBody] User updatedUser)
    {
        if (updatedUser is null || id != updatedUser.Id)
            return BadRequest();

        var existingUser = Users.FirstOrDefault(u => u.Id == id);
        if (existingUser is null)
            return NotFound();

        if (Users.Any(u => u.Id != id && string.Equals(u.Email, updatedUser.Email, StringComparison.OrdinalIgnoreCase)))
            ModelState.AddModelError("Email", "A different user already has this email address.");

        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        existingUser.Name = updatedUser.Name;
        existingUser.Email = updatedUser.Email;

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public ActionResult Delete(int id)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);
        if (user is null)
            return NotFound();

        Users.Remove(user);
        return NoContent();
    }
}
