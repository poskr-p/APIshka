using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public class CarRepository : ICarRepository
    {
        private readonly UsersDBContext _context;

        public CarRepository(UsersDBContext context)
        {
            _context = context;
        }

        // общие методы (скопировал из UserRepository, чтобы не зависить от него)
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

        // специфичные методы для Car
        public List<Car> GetCarsByUser(int userId)
        {
            return _context.Cars.Where(c => c.UserId == userId).ToList();
        }

        public List<Car> GetCarsByBrand(string brand)
        {
            return _context.Cars.Where(c => c.Brand.ToLower() == brand.ToLower()).ToList();
        }

        public Car GetCarByLicensePlate(string plate)
        {
            return _context.Cars.FirstOrDefault(c => c.LicensePlate == plate);
        }
    }
}
