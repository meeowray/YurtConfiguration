namespace YurtConfiguration.Services;

public static class DeliveryCalculator
{
    
    public static readonly Location Workshop = new(42.8746, 74.5698);

    public const int ProductionDays = 14;      
    public const double KmPerDay = 500;        
    public const decimal PricePerKm = 1.0m;    

    public static (double km, int days, decimal price) Calculate(Location customer)
    {
        double km = Location.CalculateDistance(Workshop, customer, DistanceUnits.Kilometers);
        int days = ProductionDays + (int)Math.Ceiling(km / KmPerDay);
        decimal price = Math.Round((decimal)km * PricePerKm);
        return (km, days, price);
    }
}
