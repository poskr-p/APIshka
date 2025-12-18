namespace WebApplication1.Repositories
{
    public interface IRepository
    {
        // общие методы для всех сущностей
        T Create<T>(T entity) where T : class;
        T Update<T>(T entity) where T : class;
        bool Delete<T>(T entity) where T : class;
        IEnumerable<T> GetAll<T>() where T : class;
        T GetById<T>(int id) where T : class;
    }
}
