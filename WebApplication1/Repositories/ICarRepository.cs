using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public interface ICarRepository : IRepository
    {
        List<Car> GetCarsByUser(int userId);
        List<Car> GetCarsByBrand(string brand);
        Car GetCarByLicensePlate(string plate);
    }
}
