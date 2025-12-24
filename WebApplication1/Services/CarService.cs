using AutoMapper;
using WebApplication1.DTOs;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{
   
    public interface ICarService
    {
       
        Task<List<CarDTO>> GetAllCarsAsync();

        
        Task<CarDTO?> GetCarByIdAsync(int id);

        
        Task<List<CarDTO>> GetUserCarsAsync(int userId);

       
        Task<CarDTO> CreateCarAsync(CreateCarDTO carDto);

    
        Task<decimal> GetTotalExpensesAsync(int carId);
    }

    public class CarService : ICarService
    {
        private readonly ICarRepository _carRepository;
        private readonly IExpenseRepository _expenseRepository;
        private readonly IMapper _mapper;

        public CarService(ICarRepository carRepository, IExpenseRepository expenseRepository, IMapper mapper)
        {
            _carRepository = carRepository;
            _expenseRepository = expenseRepository;
            _mapper = mapper;
        }

        public async Task<List<CarDTO>> GetAllCarsAsync()
        {
            var cars = _carRepository.GetAll<Car>().ToList();
            return _mapper.Map<List<CarDTO>>(cars);
        }

        public async Task<CarDTO?> GetCarByIdAsync(int id)
        {
            var car = _carRepository.GetById<Car>(id);
            if (car == null) return null;
            return _mapper.Map<CarDTO>(car);
        }

        public async Task<List<CarDTO>> GetUserCarsAsync(int userId)
        {
            var cars = _carRepository.GetCarsByUser(userId);
            return _mapper.Map<List<CarDTO>>(cars);
        }

        public async Task<CarDTO> CreateCarAsync(CreateCarDTO carDto)
        {
            var car = _mapper.Map<Car>(carDto);
            var created = _carRepository.Create(car);
            return _mapper.Map<CarDTO>(created);
        }

        public async Task<decimal> GetTotalExpensesAsync(int carId)
        {
            return _expenseRepository.GetTotalExpenses(carId);
        }
    }
}