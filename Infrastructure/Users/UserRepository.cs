using Domain.Entities;
using Infrastructure.Data;

namespace Infrastructure.Users;

public class UserRepository(AppDbContext context) : IUserRepository
{
    public List<User> GetAll()
    {
        return context.Users.ToList();
    }

    public User? GetById(int id)
    {
        return context.Users.Find(id);
    }
}
