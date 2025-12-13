namespace WebApplication1.Models
{
    public class Car
    {
        public int Id { get; set; }
        public string Brand { get; set; } = null!;
        public string Model { get; set; } = null!;
        public string LicensePlate { get; set; } = null!;
        public int Year { get; set; }
        public double EngineVolume { get; set; }
        public string? VIN { get; set; }
        public DateTime? InsuranceExpiryDate { get; set; }
        public DateTime? TechnicalInspectionExpiryDate { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public List<Expense> Expenses { get; set; } = new();
        public List<Refuel> Refuels { get; set; } = new();
        public List<Maintenance> Maintenances { get; set; } = new();
    }
}
