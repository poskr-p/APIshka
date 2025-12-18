using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public interface IMaintenanceRepository : IRepository
    {
        List<Maintenance> GetMaintenancesByCar(int carId);
        List<Maintenance> GetUpcomingMaintenances(int days);
    }
}
