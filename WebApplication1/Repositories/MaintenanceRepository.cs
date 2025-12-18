using WebApplication1.Models;
using Microsoft.EntityFrameworkCore;
namespace WebApplication1.Repositories
{
    public class MaintenanceRepository : IMaintenanceRepository
    {
        private readonly UsersDBContext _context;

        public MaintenanceRepository(UsersDBContext context)
        {
            _context = context;
        }

        // общие методы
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

        // специфичные методы
        public List<Maintenance> GetMaintenancesByCar(int carId)
        {
            return _context.Maintenances
                .Where(m => m.CarId == carId)
                .OrderByDescending(m => m.Date)
                .ToList();
        }

        public List<Maintenance> GetUpcomingMaintenances(int days)
        {
            var dateFrom = DateTime.Now;
            var dateTo = DateTime.Now.AddDays(days);

            return _context.Maintenances
                .Where(m => m.NextMaintenanceDate >= dateFrom &&
                           m.NextMaintenanceDate <= dateTo)
                .Include(m => m.Car)
                .ToList();
        }
    }
}
