namespace WebApplication1.DTOs
{
    public class MaintenanceDTO
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string ServiceType { get; set; } = null!;
        public decimal Cost { get; set; }
        public bool IsCompleted { get; set; }
        public string CarInfo { get; set; } = null!;
    }
}