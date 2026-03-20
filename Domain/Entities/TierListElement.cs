namespace Domain.Entities;

public class TierListElement
{
    public int Id { get; set; }
    public int TierListId { get; set; }
    public int ElementId { get; set; }
    public string Tier { get; set; }

    // Navigation properties
    public TierList TierList { get; set; }
    public Element Element { get; set; }
}
