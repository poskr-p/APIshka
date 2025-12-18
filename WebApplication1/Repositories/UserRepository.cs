using WebApplication1.Models;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly UsersDBContext _context;

        public UserRepository(UsersDBContext context)
        {
            _context = context;
        }

        // реализация общих методов
        public T Create<T>(T entity) where T : class
        {
            _context.Set<T>().Add(entity);
            _context.SaveChanges();
            return entity;
        }

        public T Update<T>(T entity) where T : class
        {
            _context.Set<T>().Update(entity);
            _context.SaveChanges();
            return entity;
        }

        public bool Delete<T>(T entity) where T : class
        {
            _context.Set<T>().Remove(entity);
            _context.SaveChanges();
            return true;
        }

        public IEnumerable<T> GetAll<T>() where T : class
        {
            return _context.Set<T>().ToList();
        }

        public T GetById<T>(int id) where T : class
        {
            return _context.Set<T>().Find(id);
        }

        // специфичные методы для User
        public User GetByEmail(string email)
        {
            return _context.Users.FirstOrDefault(u => u.Email == email);
        }

        public List<User> GetUsersByRole(int roleId)
        {
            return _context.Users.Where(u => u.RoleId == roleId).ToList();
        }
    }
}
