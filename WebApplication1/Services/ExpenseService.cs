using AutoMapper;
using WebApplication1.DTOs;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{

    public interface IExpenseService
    {

        Task<List<ExpenseDTO>> GetAllExpensesAsync();


        Task<List<ExpenseDTO>> GetCarExpensesAsync(int carId);

        Task<ExpenseDTO> AddExpenseAsync(CreateExpenseDTO expenseDto);


        Task<Dictionary<string, decimal>> GetExpenseStatsAsync(int carId);
    }

    public class ExpenseService : IExpenseService
    {
        private readonly IExpenseRepository _expenseRepository;
        private readonly IMapper _mapper;

        public ExpenseService(IExpenseRepository expenseRepository, IMapper mapper)
        {
            _expenseRepository = expenseRepository;
            _mapper = mapper;
        }

        public async Task<List<ExpenseDTO>> GetAllExpensesAsync()
        {
            var expenses = _expenseRepository.GetAll<Expense>().ToList();
            return _mapper.Map<List<ExpenseDTO>>(expenses);
        }

        public async Task<List<ExpenseDTO>> GetCarExpensesAsync(int carId)
        {
            var expenses = _expenseRepository.GetExpensesByCar(carId);
            return _mapper.Map<List<ExpenseDTO>>(expenses);
        }

        public async Task<ExpenseDTO> AddExpenseAsync(CreateExpenseDTO expenseDto)
        {
            var expense = _mapper.Map<Expense>(expenseDto);
            var created = _expenseRepository.Create(expense);
            return _mapper.Map<ExpenseDTO>(created);
        }

        public async Task<Dictionary<string, decimal>> GetExpenseStatsAsync(int carId)
        {
            var expenses = _expenseRepository.GetExpensesByCar(carId);
            var stats = new Dictionary<string, decimal>();

            foreach (var expense in expenses)
            {
                var typeName = expense.ExpenseType?.Name ?? "неизвестно";
                if (stats.ContainsKey(typeName))
                    stats[typeName] += expense.Amount;
                else
                    stats[typeName] = expense.Amount;
            }

            return stats;
        }
    }
}