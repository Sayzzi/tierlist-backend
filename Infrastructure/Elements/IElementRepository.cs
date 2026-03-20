using Domain.Entities;

namespace Infrastructure.Elements;

public interface IElementRepository
{
    // Récupère tous les éléments (films, séries, jeux vidéo)
    List<Element> GetAll();

    // Récupère un élément par son ID
    Element? GetById(int id);

    // Crée un nouvel élément (Film, Série ou Jeu vidéo)
    Element Create(string nomElement, string categorie);
}
