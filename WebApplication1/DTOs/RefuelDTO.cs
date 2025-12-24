namespace WebApplication1.DTOs
{

    public class RefuelDTO
    {

        public int Id { get; set; }


        public DateTime Date { get; set; }

        public decimal PricePerLiter { get; set; }


        public decimal Liters { get; set; }

        public decimal TotalAmount { get; set; }


        public int Odometer { get; set; }

        public string? FuelType { get; set; }

        public string? GasStation { get; set; }


        public int CarId { get; set; }


        public string? CarInfo { get; set; }


        public decimal? CostPer100Km { get; set; }
    }


    public class CreateRefuelDTO
    {

        public DateTime Date { get; set; }


        public decimal PricePerLiter { get; set; }


        public decimal Liters { get; set; }


        public int Odometer { get; set; }


        public string? FuelType { get; set; }


        public string? GasStation { get; set; }

        public int CarId { get; set; }
    }
    

    public class RefuelStatsDTO
    {

        public int CarId { get; set; }

       
        public int TotalRefuels { get; set; }

      
        public decimal TotalLiters { get; set; }

       
        public decimal TotalCost { get; set; }

        
        public decimal AveragePricePerLiter { get; set; }

        
        public decimal? AverageConsumption { get; set; }

       
        public DateTime? LastRefuelDate { get; set; }

      
        public int? KilometersSinceLastRefuel { get; set; }
    }

    
    public class FuelConsumptionDTO
    {
        public int CarId { get; set; }

       
        public string Period { get; set; } = null!;

       
        public decimal AverageConsumption { get; set; }

       
        public int TotalDistance { get; set; }

        public decimal TotalFuel { get; set; }

       
        public decimal CostPer100Km { get; set; }
    }
}