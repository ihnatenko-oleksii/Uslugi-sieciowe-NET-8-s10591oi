using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using BlogCMS.Constants;
using BlogCMS.Models;

namespace BlogCMS.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LoginController(IConfiguration config) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost]
    public ActionResult<string> Login([FromBody] LoginModel userLogin)
    {
        var user = Authenticate(userLogin);
        if (user is null)
        {
            return NotFound("user not found");
        }

        var token = GenerateToken(user);
        return Ok(token);
    }

    private string GenerateToken(LoginModel user)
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

    private static LoginModel? Authenticate(LoginModel userLogin)
    {
        return UserConstants.Users.FirstOrDefault(user =>
            user.Username.Equals(userLogin.Username, StringComparison.OrdinalIgnoreCase) &&
            user.Password == userLogin.Password);
    }
}
