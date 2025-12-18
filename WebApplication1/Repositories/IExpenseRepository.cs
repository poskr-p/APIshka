using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public interface IExpenseRepository : IRepository
    {
        List<Expense> GetExpensesByCar(int carId);
        List<Expense> GetExpensesByType(int typeId);
        decimal GetTotalExpenses(int carId);
    }
}
