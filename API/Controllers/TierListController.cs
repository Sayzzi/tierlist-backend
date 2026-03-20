using System.Security.Claims;
using API.DTOs.TierList;
using Infrastructure.TierLists;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TierListController(ITierListRepository tierListRepository) : ControllerBase
{
    /// GET api/tierlist get les tiers lists pas besoin d'ête co
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<List<TierListReadDto>> GetAll()
    {
        var tierLists = tierListRepository.GetAll();

        var result = tierLists.Select(t => new TierListReadDto
        {
            Id = t.Id,
            NomTierList = t.Nom_TierList,
            IdUtilisateur = t.IdUtilisateur,
            NomProprietaire = t.User?.Nom ?? "",
            PrenomProprietaire = t.User?.Prenom ?? ""
        }).ToList();

        return Ok(result);
    }

    /// GET api/tierlist/{id} get la tier list via son id
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<TierListReadDto> GetById(int id)
    {
        var tierList = tierListRepository.GetById(id);

        if (tierList == null)
        {
            return NotFound("Tier-list non trouvée");
        }

        return Ok(new TierListReadDto
        {
            Id = tierList.Id,
            NomTierList = tierList.Nom_TierList,
            IdUtilisateur = tierList.IdUtilisateur,
            NomProprietaire = tierList.User?.Nom ?? "",
            PrenomProprietaire = tierList.User?.Prenom ?? ""
        });
    }

    /// POST api/tierlist creer une tier list, doit être connectère
    [HttpPost]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<TierListReadDto> Create(TierListCreateDto dto)
    {
        // Récupère l'ID de l'utilisateur depuis le token JWT
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var tierList = tierListRepository.Create(dto.NomTierList, userId);

        var result = new TierListReadDto
        {
            Id = tierList.Id,
            NomTierList = tierList.Nom_TierList,
            IdUtilisateur = tierList.IdUtilisateur
        };

        return Ok(result);
    }

    /// DELETE api/tierlist/{id} supprimer notre tier list à nous
    [HttpDelete("{id}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult Delete(int id)
    {
        var tierList = tierListRepository.GetById(id);

        if (tierList == null)
        {
            return NotFound("Tier-list non trouvée");
        }

        // Vérifie que l'utilisateur connecté est le proprio
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        if (tierList.IdUtilisateur != userId)
        {
            return Forbid("Vous n'êtes pas le propriétaire de cette tier-list");
        }

        tierListRepository.Delete(id);

        return NoContent();
    }
}
