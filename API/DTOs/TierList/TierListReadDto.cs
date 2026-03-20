namespace API.DTOs.TierList;

public class TierListReadDto
{
    public int Id { get; set; }
    public string NomTierList { get; set; }
    public int IdUtilisateur { get; set; }
    public string NomProprietaire { get; set; }
    public string PrenomProprietaire { get; set; }
}
