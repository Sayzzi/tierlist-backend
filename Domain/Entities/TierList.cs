namespace Domain.Entities;

public class TierList
{
    public int Id { get; set; }
    public string Nom_TierList { get; set; }
    public int IdUtilisateur { get; set; }

    // Navigation property
    public User User { get; set; }
}
