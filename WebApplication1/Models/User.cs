namespace WebApplication1.Models
{
    public class User
    {
        public int Id { get; set; }
        public string name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string GithubLinq { get; set; } = null!;

        public int RoleId { get; set; }
        public Role Role { get; set; }

        // Добавляем связь с автомобилями
        public List<Car> Cars { get; set; } = new();
        public List<Reminder> Reminders { get; set; } = new();
    }
}
