using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public interface IRefuelRepository : IRepository
    {
        List<Refuel> GetRefuelsByCar(int carId);
        Refuel GetLastRefuel(int carId);
        decimal GetAverageConsumption(int carId);
    }
}
