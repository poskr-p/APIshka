namespace WebApplication1.DTOs
{
    
    public class CarDTO
    {
        
        public int Id { get; set; }

        public string Brand { get; set; } = null!;

       
        public string Model { get; set; } = null!;

       
        public string LicensePlate { get; set; } = null!;

        public int Year { get; set; }

       
        public double EngineVolume { get; set; }

       
        public string? VIN { get; set; }

        public int UserId { get; set; }

        public string? OwnerName { get; set; }


        public DateTime? InsuranceExpiryDate { get; set; }

        public DateTime? TechnicalInspectionExpiryDate { get; set; }


        public decimal? TotalExpenses { get; set; }
    }

    public class CreateCarDTO
    {
       
        public string Brand { get; set; } = null!;


        public string Model { get; set; } = null!;


        public string LicensePlate { get; set; } = null!;

        public int Year { get; set; }

        
        public double EngineVolume { get; set; }

       
        public string? VIN { get; set; }

       
        public DateTime? InsuranceExpiryDate { get; set; }

     
        public DateTime? TechnicalInspectionExpiryDate { get; set; }

        
        public int UserId { get; set; }
    }

   
    public class UpdateCarDTO
    {
        
        public string? LicensePlate { get; set; }

       
        public DateTime? InsuranceExpiryDate { get; set; }

        
        public DateTime? TechnicalInspectionExpiryDate { get; set; }

       
        public string? VIN { get; set; }
    }

   
    public class CarStatsDTO
    {
        
        public int CarId { get; set; }

        
        public string CarInfo { get; set; } = null!;

        
        public decimal TotalExpenses { get; set; }

       
        public int RefuelCount { get; set; }

        
        public int MaintenanceCount { get; set; }

        
        public decimal? AverageFuelConsumption { get; set; }
    }
}