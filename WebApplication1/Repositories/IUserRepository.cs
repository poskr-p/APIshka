using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public interface IUserRepository : IRepository
    {
        // методы из родительского интерфейса + свои
        User GetByEmail(string email);
        List<User> GetUsersByRole(int roleId);
    }
}
