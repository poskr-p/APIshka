namespace WebApplication1.Models
{
    public class Refuel
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public decimal PricePerLiter { get; set; }
        public decimal Liters { get; set; }
        public decimal TotalAmount { get; set; }
        public int Odometer { get; set; }
        public string? FuelType { get; set; } // "95", "92", "Дизель", "Газ"
        public string? GasStation { get; set; }

        public int CarId { get; set; }
        public Car Car { get; set; }
    }
}
