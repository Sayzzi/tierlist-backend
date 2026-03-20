using Domain.Entities;

namespace Infrastructure.TierLists;

public interface ITierListRepository
{
    // Récupère toutes les tier-lists (accessible sans authentification)
    List<TierList> GetAll();

    // Récupère une tier-list par son ID avec ses détails
    TierList? GetById(int id);

    // Crée une nouvelle tier-list pour un utilisateur
    TierList Create(string nomTierList, int proprietaireId);

    // Supprime une tier-list (cascade sur les éléments classés)
    bool Delete(int tierListId);
}
