using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public interface IReminderRepository : IRepository
    {
        List<Reminder> GetRemindersByUser(int userId);
        List<Reminder> GetRemindersByCar(int carId);
        List<Reminder> GetUpcomingReminders(int days);
    }
}
