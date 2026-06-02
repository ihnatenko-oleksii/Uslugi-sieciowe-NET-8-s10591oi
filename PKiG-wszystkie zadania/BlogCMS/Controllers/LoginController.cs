using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using BlogCMS.Data;
using BlogCMS.Models;

namespace BlogCMS.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LoginController(IConfiguration config, BlogDbContext dbContext) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost]
    public async Task<ActionResult<string>> Login([FromBody] LoginModel userLogin)
    {
        var user = await AuthenticateAsync(userLogin);
        if (user is null)
        {
            return NotFound("user not found");
        }

        var token = GenerateToken(user);
        return Ok(token);
    }

    private string GenerateToken(AppUser user)
    {
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
        Claim[] claims =
        [
            new Claim(ClaimTypes.NameIdentifier, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
        ];

        var token = new JwtSecurityToken(
            config["Jwt:Issuer"],
            config["Jwt:Audience"],
            claims,
            expires: DateTime.UtcNow.AddMinutes(15),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private async Task<AppUser?> AuthenticateAsync(LoginModel userLogin)
    {
        return await dbContext.Users.FirstOrDefaultAsync(user =>
            user.Username.ToLower() == userLogin.Username.ToLower() &&
            user.Password == userLogin.Password);
    }
}
