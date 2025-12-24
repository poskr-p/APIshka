// Mappings/MappingProfile.cs
using AutoMapper;
using WebApplication1.Models;
using WebApplication1.DTOs;

namespace WebApplication1
{
    
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // пользователи
            CreateMap<User, UserDTO>()
                .ForMember(dest => dest.RoleName,
                           opt => opt.MapFrom(src => src.Role != null ? src.Role.Name : "неизвестно"));

            CreateMap<CreateUserDTO, User>();
            CreateMap<UpdateUserDTO, User>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            // автомобили
            CreateMap<Car, CarDTO>()
                .ForMember(dest => dest.OwnerName,
                           opt => opt.MapFrom(src => src.User != null ? src.User.name : "неизвестно"))
                .ForMember(dest => dest.TotalExpenses,
                           opt => opt.Ignore());

            CreateMap<CreateCarDTO, Car>();
            CreateMap<UpdateCarDTO, Car>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            // расходы
            CreateMap<Expense, ExpenseDTO>()
                .ForMember(dest => dest.ExpenseType,
                           opt => opt.MapFrom(src => src.ExpenseType != null ? src.ExpenseType.Name : "неизвестно"))
                .ForMember(dest => dest.CarInfo,
                           opt => opt.MapFrom(src =>
                               src.Car != null ? $"{src.Car.Brand} {src.Car.Model}" : "неизвестно"));

            CreateMap<CreateExpenseDTO, Expense>();

            // заправки
            CreateMap<Refuel, RefuelDTO>()
                .ForMember(dest => dest.CarInfo,
                           opt => opt.MapFrom(src =>
                               src.Car != null ? $"{src.Car.Brand} {src.Car.Model}" : "неизвестно"))
                .ForMember(dest => dest.CostPer100Km,
                           opt => opt.Ignore());

            CreateMap<CreateRefuelDTO, Refuel>()
                .ForMember(dest => dest.TotalAmount,
                           opt => opt.MapFrom(src => src.PricePerLiter * src.Liters));

            // обслуживание
            CreateMap<Maintenance, MaintenanceDTO>()
                .ForMember(dest => dest.CarInfo,
                           opt => opt.MapFrom(src =>
                               src.Car != null ? $"{src.Car.Brand} {src.Car.Model}" : "неизвестно"));
        }
    }
}