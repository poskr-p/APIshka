using WebApplication1.Models;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Repositories
{
    public class ReminderRepository : IReminderRepository
    {
        private readonly UsersDBContext _context;

        public ReminderRepository(UsersDBContext context)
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
        public List<Reminder> GetRemindersByUser(int userId)
        {
            return _context.Reminders
                .Include(r => r.Car)
                .Where(r => r.UserId == userId && !r.IsCompleted)
                .OrderBy(r => r.DueDate)
                .ToList();
        }

        public List<Reminder> GetRemindersByCar(int carId)
        {
            return _context.Reminders
                .Where(r => r.CarId == carId && !r.IsCompleted)
                .OrderBy(r => r.DueDate)
                .ToList();
        }

        public List<Reminder> GetUpcomingReminders(int days)
        {
            var dateFrom = DateTime.Now;
            var dateTo = DateTime.Now.AddDays(days);

            return _context.Reminders
                .Where(r => r.DueDate >= dateFrom &&
                           r.DueDate <= dateTo &&
                           !r.IsCompleted)
                .Include(r => r.Car)
                .Include(r => r.User)
                .ToList();
        }
    }
}
