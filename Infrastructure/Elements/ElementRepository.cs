using Domain.Entities;
using Infrastructure.Data;

namespace Infrastructure.Elements;

public class ElementRepository(AppDbContext context) : IElementRepository
{
    public List<Element> GetAll()
    {
        return context.Elements.ToList();
    }

    public Element? GetById(int id)
    {
        return context.Elements.Find(id);
    }

    public Element Create(string nomElement, string categorie)
    {
        var element = new Element
        {
            Nom_Element = nomElement,
            Categorie = categorie
        };

        context.Elements.Add(element);
        context.SaveChanges();

        return element;
    }
}
