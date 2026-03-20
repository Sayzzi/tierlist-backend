using Domain.Entities;

namespace Infrastructure.Users;

public interface IUserRepository
{
    // Récupère tous les utilisateurs pour la liste déroulante de connexion
    List<User> GetAll();

    // Récupère un utilisateur par son ID pour vérifier l'authentification
    User? GetById(int id);
}
