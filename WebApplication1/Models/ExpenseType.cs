namespace WebApplication1.Models
{
    public class ExpenseType
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }

        public List<Expense> Expenses { get; set; } = new();
    }
}
