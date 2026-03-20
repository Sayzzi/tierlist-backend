using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.TierListElements;

public class TierListElementRepository(AppDbContext context) : ITierListElementRepository
{
    public TierListElement AjouterElement(int tierListId, int elementId, string tier)
    {
        var tierListElement = new TierListElement
        {
            TierListId = tierListId,
            ElementId = elementId,
            Tier = tier
        };

        context.TierListElements.Add(tierListElement);
        context.SaveChanges();

        return tierListElement;
    }

    public bool ChangerTier(int tierListId, int elementId, string nouveauTier)
    {
        var entry = context.TierListElements
            .FirstOrDefault(tle => tle.TierListId == tierListId && tle.ElementId == elementId);

        if (entry == null)
            return false;

        entry.Tier = nouveauTier;
        context.SaveChanges();

        return true;
    }

    public bool RetirerElement(int tierListId, int elementId)
    {
        var entry = context.TierListElements
            .FirstOrDefault(tle => tle.TierListId == tierListId && tle.ElementId == elementId);

        if (entry == null)
            return false;

        context.TierListElements.Remove(entry);
        context.SaveChanges();

        return true;
    }

    public List<TierListElement> GetElementsDeTierList(int tierListId)
    {
        return context.TierListElements
            .Include(tle => tle.Element)
            .Where(tle => tle.TierListId == tierListId)
            .ToList();
    }
}
