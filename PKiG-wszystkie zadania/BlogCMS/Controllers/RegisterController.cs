using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BlogCMS.Data;
using BlogCMS.Models;

namespace BlogCMS.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class RegisterController(BlogDbContext dbContext) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<LoginModel>> Register([FromBody] RegisterModel registerModel)
    {
        var existingUser = await dbContext.Users
            .AnyAsync(user => user.Username.ToLower() == registerModel.Username.ToLower());

        if (existingUser)
        {
            return Conflict("user already exists");
        }

        var user = new AppUser
        {
            Username = registerModel.Username,
            Password = registerModel.Password,
            Role = "Admin"
        };

        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();

        return Ok(new LoginModel
        {
            Username = user.Username,
            Password = user.Password,
            Role = user.Role
        });
    }
}
