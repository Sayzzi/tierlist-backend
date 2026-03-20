namespace Domain.Entities;

/// Entité représentant un utilisateur dans le système.
/// Cette classe est utilisée pour l'authentification JWT.

public class User
{
    // Identifiant unique de l'utilisateur
    public int Id { get; set; }

    // Nom  pour la connexion
    public string Nom { get; set; }
    
    //Prénom pour la connextion
    public string Prenom { get; set; }
    
    
    
}
