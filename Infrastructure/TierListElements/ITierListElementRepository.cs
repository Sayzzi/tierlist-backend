using Domain.Entities;

namespace Infrastructure.TierListElements;

public interface ITierListElementRepository
{
    // Ajoute un élément dans une tier-list avec un tier (S, A, B, C, D...)
    TierListElement AjouterElement(int tierListId, int elementId, string tier);

    // Change le tier d'un élément déjà classé (ex: de B vers S)
    bool ChangerTier(int tierListId, int elementId, string nouveauTier);

    // Retire un élément d'une tier-list
    bool RetirerElement(int tierListId, int elementId);

    // Liste tous les éléments classés d'une tier-list
    List<TierListElement> GetElementsDeTierList(int tierListId);
}
