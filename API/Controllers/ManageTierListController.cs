using System.Security.Claims;
using API.DTOs.TierListElement;
using Infrastructure.TierListElements;
using Infrastructure.TierLists;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/tierlist/{tierListId}/elements")]
[Authorize]
public class ManageTierListController(
    ITierListElementRepository tierListElementRepository,
    ITierListRepository tierListRepository) : ControllerBase
{
    /// GET api/tierlist/{tierListId}/elements - Liste les éléments d'une tier-list
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<List<TierListElementReadDto>> GetElements(int tierListId)
    {
        var tierList = tierListRepository.GetById(tierListId);
        if (tierList == null)
        {
            return NotFound("Tier-list non trouvée");
        }

        var elements = tierListElementRepository.GetElementsDeTierList(tierListId);

        var result = elements.Select(tle => new TierListElementReadDto
        {
            Id = tle.Id,
            TierListId = tle.TierListId,
            ElementId = tle.ElementId,
            NomElement = tle.Element?.Nom_Element ?? "",
            Categorie = tle.Element?.Categorie ?? "",
            Tier = tle.Tier
        }).ToList();

        return Ok(result);
    }

    /// POST api/tierlist/{tierListId}/elements - Ajoute un élément dans une tier-list
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<TierListElementReadDto> AjouterElement(int tierListId, TierListElementCreateDto dto)
    {
        // Vérifie que la tier-list existe
        var tierList = tierListRepository.GetById(tierListId);
        if (tierList == null)
        {
            return NotFound("Tier-list non trouvée");
        }

        // Vérifie que l'utilisateur est le propriétaire
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        if (tierList.IdUtilisateur != userId)
        {
            return Forbid();
        }

        var element = tierListElementRepository.AjouterElement(tierListId, dto.ElementId, dto.Tier);

        var result = new TierListElementReadDto
        {
            Id = element.Id,
            TierListId = element.TierListId,
            ElementId = element.ElementId,
            Tier = element.Tier
        };

        return Ok(result);
    }

    /// PUT api/tierlist/{tierListId}/elements/{elementId} - Change le tier d'un élément
    [HttpPut("{elementId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult ChangerTier(int tierListId, int elementId, TierListElementUpdateDto dto)
    {
        // Vérifie que la tier-list existe
        var tierList = tierListRepository.GetById(tierListId);
        if (tierList == null)
        {
            return NotFound("Tier-list non trouvée");
        }

        // Vérifie que l'utilisateur est le propriétaire
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        if (tierList.IdUtilisateur != userId)
        {
            return Forbid();
        }

        var success = tierListElementRepository.ChangerTier(tierListId, elementId, dto.NouveauTier);

        if (!success)
        {
            return NotFound("Élément non trouvé dans cette tier-list");
        }

        return Ok("Tier modifié");
    }

    /// DELETE api/tierlist/{tierListId}/elements/{elementId} - Retire un élément de la tier-list
    [HttpDelete("{elementId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult RetirerElement(int tierListId, int elementId)
    {
        // Vérifie que la tier-list existe
        var tierList = tierListRepository.GetById(tierListId);
        if (tierList == null)
        {
            return NotFound("Tier-list non trouvée");
        }

        // Vérifie que l'utilisateur est le propriétaire
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        if (tierList.IdUtilisateur != userId)
        {
            return Forbid();
        }

        var success = tierListElementRepository.RetirerElement(tierListId, elementId);

        if (!success)
        {
            return NotFound("Élément non trouvé dans cette tier-list");
        }

        return NoContent();
    }
}
