using API.DTOs.Auth;
using API.DTOs.User;
using API.Service;
using Infrastructure.Users;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(JwtService jwtService, IUserRepository userRepository) : ControllerBase
{
    /// GET api/users - Liste des utilisateurs pour la liste déroulante
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<List<UserReadDto>> GetAll()
    {
        var users = userRepository.GetAll();

        var result = users.Select(u => new UserReadDto
        {
            Id = u.Id,
            Nom = u.Nom,
            Prenom = u.Prenom
        }).ToList();

        return Ok(result);
    }

    /// POST api/users/login - Connexion (sélection dans liste déroulante)
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<TokenDto> Login(LoginDto loginDto)
    {
        var user = userRepository.GetById(loginDto.UserId);

        if (user == null)
        {
            return NotFound("Utilisateur non trouvé");
        }

        var token = jwtService.GenererToken(user);

        // Stocke le token dans un cookie HttpOnly
        Response.Cookies.Append("jwt", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Expires = DateTime.Now.AddDays(1)
        });

        return Ok(new TokenDto
        {
            UserId = user.Id,
            Nom = user.Nom,
            Prenom = user.Prenom
        });
    }

    /// POST api/users/logout  déconnexion (supprime le cookie)
    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult Logout()
    {
        Response.Cookies.Delete("jwt", new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None
        });

        return Ok("Déconnecté");
    }
}
