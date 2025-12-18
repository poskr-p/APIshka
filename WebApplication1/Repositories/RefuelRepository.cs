using WebApplication1.Models;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Repositories
{
    public class RefuelRepository : IRefuelRepository
    {
        private readonly UsersDBContext _context;

        public RefuelRepository(UsersDBContext context)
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
        public List<Refuel> GetRefuelsByCar(int carId)
        {
            return _context.Refuels
                .Where(r => r.CarId == carId)
                .OrderByDescending(r => r.Date)
                .ToList();
        }

        public Refuel GetLastRefuel(int carId)
        {
            return _context.Refuels
                .Where(r => r.CarId == carId)
                .OrderByDescending(r => r.Date)
                .FirstOrDefault();
        }

        public decimal GetAverageConsumption(int carId)
        {
            var refuels = GetRefuelsByCar(carId);
            if (refuels.Count < 2) return 0;

            // тут могла бы быть логика расчета расхода
            // но пока заглушка
            return 8.5m; // л/100км
        }
    }
}
