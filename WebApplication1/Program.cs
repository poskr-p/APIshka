using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WebApplication1;
using WebApplication1.Middleware;
using WebApplication1.Models;
using WebApplication1.Repositories;
using WebApplication1.Services;
using WebApplication1.Mappings;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
        options.JsonSerializerOptions.WriteIndented = true;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



var mapperConfig = new MapperConfiguration(cfg =>
{
    cfg.AddProfile(new MappingProfile());
});

IMapper mapper = mapperConfig.CreateMapper();
builder.Services.AddSingleton(mapper);


//сервисы
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICarService, CarService>();
builder.Services.AddScoped<IExpenseService, ExpenseService>();

string connString = builder.Configuration.GetConnectionString("PostgreConnection");

builder.Services.AddDbContext<UsersDBContext>(opt =>
opt.UseNpgsql(connString));
// ¬ Program.cs, после AddDbContext, добавить:
builder.Services.AddScoped<IRepository, UserRepository>(); // базовый можно любой
//репо
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICarRepository, CarRepository>();
builder.Services.AddScoped<IExpenseRepository, ExpenseRepository>();
builder.Services.AddScoped<IRefuelRepository, RefuelRepository>();
builder.Services.AddScoped<IMaintenanceRepository, MaintenanceRepository>();
builder.Services.AddScoped<IReminderRepository, ReminderRepository>();
var app = builder.Build();




if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    try
    {
        var db = services.GetRequiredService<UsersDBContext>();

        if (!db.Roles.Any())
        {
            Console.WriteLine("база пуста€, добавл€ю тестовые данные...");

            // 1) роли
            var role1 = new Role { Name = "админ", Description = "главный" };
            var role2 = new Role { Name = "юзер", Description = "обычный пользователь" };
            db.Roles.Add(role1);
            db.Roles.Add(role2);
            db.SaveChanges();
            Console.WriteLine("добавил 2 роли");

            // 2) юзеры
            var user1 = new User
            {
                name = "вас€ пупкин",
                Email = "vasya@mail.ru",
                Phone = "89161234567",
                GithubLinq = "https://github.com/vasya",
                RoleId = role1.Id
            };
            var user2 = new User
            {
                name = "маша иванова",
                Email = "masha@gmail.com",
                Phone = "89031234567",
                GithubLinq = "https://github.com/masha",
                RoleId = role2.Id
            };
            db.Users.Add(user1);
            db.Users.Add(user2);
            db.SaveChanges();
            Console.WriteLine("добавил 2 пользователей");

            // 3) типы расходов
            var expType1 = new ExpenseType { Name = "бензин", Description = "заправка" };
            var expType2 = new ExpenseType { Name = "ремонт", Description = "починка рулевой рейки" };
            db.ExpenseTypes.Add(expType1);
            db.ExpenseTypes.Add(expType2);
            db.SaveChanges();
            Console.WriteLine("добавил 2 типа расходов");

            // 4) машины
            var car1 = new Car
            {
                Brand = "лада",
                Model = "веста",
                LicensePlate = "а123аа777",
                Year = 2018,
                EngineVolume = 1.8,
                VIN = "XTA12345678901234",
                InsuranceExpiryDate = DateTime.Now.AddDays(60),
                TechnicalInspectionExpiryDate = DateTime.Now.AddDays(30),
                UserId = user1.Id
            };
            var car2 = new Car
            {
                Brand = "шкода",
                Model = "октави€",
                LicensePlate = "в456вв777",
                Year = 2020,
                EngineVolume = 1.6,
                VIN = "TMB65432109876543",
                InsuranceExpiryDate = DateTime.Now.AddDays(90),
                TechnicalInspectionExpiryDate = DateTime.Now.AddDays(45),
                UserId = user2.Id
            };
            db.Cars.Add(car1);
            db.Cars.Add(car2);
            db.SaveChanges();
            Console.WriteLine("добавил 2 машины");

            // 5) заправки
            var refuel1 = new Refuel
            {
                Date = DateTime.Now.AddDays(-10),
                PricePerLiter = 52.30m,
                Liters = 40.5m,
                TotalAmount = 2118.15m,
                Odometer = 75000,
                FuelType = "92",
                GasStation = "лукойл",
                CarId = car1.Id
            };
            var refuel2 = new Refuel
            {
                Date = DateTime.Now.AddDays(-5),
                PricePerLiter = 54.10m,
                Liters = 35.0m,
                TotalAmount = 1893.50m,
                Odometer = 45000,
                FuelType = "95",
                GasStation = "газпром",
                CarId = car2.Id
            };
            db.Refuels.Add(refuel1);
            db.Refuels.Add(refuel2);
            db.SaveChanges();
            Console.WriteLine("добавил 2 заправки");

            // 6) обслуживание
            var maint1 = new Maintenance
            {
                Date = DateTime.Now.AddDays(-20),
                Odometer = 74000,
                ServiceType = "замена масла",
                Description = "помен€л масло и фильтр",
                Cost = 3000.00m,
                ServiceCenter = "вас€-сервис",
                IsCompleted = true,
                NextMaintenanceDate = DateTime.Now.AddMonths(6),
                NextMaintenanceOdometer = 80000,
                CarId = car1.Id
            };
            var maint2 = new Maintenance
            {
                Date = DateTime.Now.AddDays(-15),
                Odometer = 44000,
                ServiceType = "диагностика",
                Description = "проверка подвески",
                Cost = 2000.00m,
                ServiceCenter = "официальный дилер",
                IsCompleted = true,
                NextMaintenanceDate = DateTime.Now.AddMonths(3),
                NextMaintenanceOdometer = 50000,
                CarId = car2.Id
            };
            db.Maintenances.Add(maint1);
            db.Maintenances.Add(maint2);
            db.SaveChanges();
            Console.WriteLine("добавил 2 записи по обслуживанию");

            // 7) расходы
            var exp1 = new Expense
            {
                Date = DateTime.Now.AddDays(-3),
                Amount = 500.00m,
                Description = "помывл машину",
                ReceiptPhotoUrl = null,
                CarId = car1.Id,
                ExpenseTypeId = expType2.Id
            };
            var exp2 = new Expense
            {
                Date = DateTime.Now.AddDays(-1),
                Amount = 200.00m,
                Description = "купил дворники",
                ReceiptPhotoUrl = null,
                CarId = car2.Id,
                ExpenseTypeId = expType2.Id
            };
            db.Expenses.Add(exp1);
            db.Expenses.Add(exp2);
            db.SaveChanges();
            Console.WriteLine("добавил 2 расхода");

            // 8) напоминани€
            var rem1 = new Reminder
            {
                Title = "страховка",
                Description = "надо продлить осаго",
                DueDate = DateTime.Now.AddDays(50),
                IsCompleted = false,
                ReminderType = "страховка",
                CarId = car1.Id,
                UserId = user1.Id
            };
            var rem2 = new Reminder
            {
                Title = "техосмотр",
                Description = "подходит срок техосмотра",
                DueDate = DateTime.Now.AddDays(25),
                IsCompleted = false,
                ReminderType = "то",
                CarId = car2.Id,
                UserId = user2.Id
            };
            db.Reminders.Add(rem1);
            db.Reminders.Add(rem2);
            db.SaveChanges();
            Console.WriteLine("добавил 2 напоминани€");

            Console.WriteLine("всЄ готово, данные добавлены!");
            Console.WriteLine($"итого в базе: ролей - {db.Roles.Count()}, юзеров - {db.Users.Count()}, машин - {db.Cars.Count()}");
        }
        else
        {
            Console.WriteLine("в базе уже есть данные, не добавл€ю ничего");
            Console.WriteLine($"сейчас в базе: ролей - {db.Roles.Count()}, юзеров - {db.Users.Count()}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"ой, ошибка: {ex.Message}");
        if (ex.InnerException != null)
        {
            Console.WriteLine($"подробнее: {ex.InnerException.Message}");
        }
    }
}
app.UseMiddleware<ExceptionMiddleware>();

app.Run();