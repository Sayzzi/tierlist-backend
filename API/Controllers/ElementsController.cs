using API.DTOs.Element;
using Infrastructure.Elements;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ElementsController(IElementRepository elementRepository) : ControllerBase
{
    /// GET api/elements, récupèrer tout les éléments pour les classes
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<List<ElementReadDto>> GetAll()
    {
        var elements = elementRepository.GetAll();

        var result = elements.Select(e => new ElementReadDto
        {
            Id = e.Id,
            NomElement = e.Nom_Element,
            Categorie = e.Categorie
        }).ToList();

        return Ok(result);
    }

    /// GET api/elements/{id} get l'élement via son id
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<ElementReadDto> GetById(int id)
    {
        var element = elementRepository.GetById(id);

        if (element == null)
        {
            return NotFound("Élément non trouvé");
        }

        return Ok(new ElementReadDto
        {
            Id = element.Id,
            NomElement = element.Nom_Element,
            Categorie = element.Categorie
        });
    }

    /// POST api/elements create d'un  élément (doot être connecter)
    [HttpPost]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<ElementReadDto> Create(ElementCreateDto dto)
    {
        var element = elementRepository.Create(dto.NomElement, dto.Categorie);

        var result = new ElementReadDto
        {
            Id = element.Id,
            NomElement = element.Nom_Element,
            Categorie = element.Categorie
        };

        return Ok(result);
        
    }
}
