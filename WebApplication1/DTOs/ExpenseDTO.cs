namespace WebApplication1.DTOs
{
    public class ExpenseDTO
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; } = null!;
        public string ExpenseType { get; set; } = null!;
        public string CarInfo { get; set; } = null!;
    }

    public class CreateExpenseDTO
    {
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; } = null!;
        public int CarId { get; set; }
        public int ExpenseTypeId { get; set; }
    }
}