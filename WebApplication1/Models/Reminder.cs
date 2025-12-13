namespace WebApplication1.Models
{
    public class Reminder
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public DateTime DueDate { get; set; }
        public bool IsCompleted { get; set; } = false;
        public string? ReminderType { get; set; } // "Страховка", "ТО", "Налог", "Другое"

        public int CarId { get; set; }
        public Car Car { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }
    }
}
