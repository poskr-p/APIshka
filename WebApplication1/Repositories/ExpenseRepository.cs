using WebApplication1.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;namespace WebApplication1.Repositories
{
    public class ExpenseRepository : IExpenseRepository
    {
        private readonly UsersDBContext _context;

        public ExpenseRepository(UsersDBContext context)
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
        public List<Expense> GetExpensesByCar(int carId)
        {
            return _context.Expenses
                .Include(e => e.ExpenseType)
                .Where(e => e.CarId == carId)
                .ToList();
        }

        public List<Expense> GetExpensesByType(int typeId)
        {
            return _context.Expenses
                .Include(e => e.Car)
                .Where(e => e.ExpenseTypeId == typeId)
                .ToList();
        }

        public decimal GetTotalExpenses(int carId)
        {
            return _context.Expenses
                .Where(e => e.CarId == carId)
                .Sum(e => e.Amount);
        }
    }
}
