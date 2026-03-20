using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.TierLists;

public class TierListRepository(AppDbContext context) : ITierListRepository
{
    public List<TierList> GetAll()
    {
        return context.TierLists
            .Include(t => t.User)
            .ToList();
    }

    public TierList? GetById(int id)
    {
        return context.TierLists
            .Include(t => t.User)
            .FirstOrDefault(t => t.Id == id);
    }

    public TierList Create(string nomTierList, int proprietaireId)
    {
        var tierList = new TierList
        {
            Nom_TierList = nomTierList,
            IdUtilisateur = proprietaireId
        };

        context.TierLists.Add(tierList);
        context.SaveChanges();

        return tierList;
    }

    public bool Delete(int tierListId)
    {
        var tierList = context.TierLists.Find(tierListId);

        if (tierList == null)
            return false;

        context.TierLists.Remove(tierList);
        context.SaveChanges();

        return true;
    }
}
