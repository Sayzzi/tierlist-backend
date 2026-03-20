namespace API.DTOs.TierListElement;

public class TierListElementReadDto
{
    public int Id { get; set; }
    public int TierListId { get; set; }
    public int ElementId { get; set; }
    public string NomElement { get; set; }
    public string Categorie { get; set; }
    public string Tier { get; set; }
}
