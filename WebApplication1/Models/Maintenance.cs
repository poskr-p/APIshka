namespace WebApplication1.Models
{
    public class Maintenance
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int Odometer { get; set; }
        public string ServiceType { get; set; } = null!; // "Замена масла", "ТО", "Ремонт"
        public string Description { get; set; } = null!;
        public decimal Cost { get; set; }
        public string? ServiceCenter { get; set; }
        public bool IsCompleted { get; set; } = true;
        public DateTime? NextMaintenanceDate { get; set; }
        public int? NextMaintenanceOdometer { get; set; }

        public int CarId { get; set; }
        public Car Car { get; set; }
    }
}
