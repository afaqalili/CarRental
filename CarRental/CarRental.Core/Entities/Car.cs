using CarRental.Core.Enums;

namespace CarRental.Core.Entities;

public class Car : BaseEntity
{
    private static int _count = 1;
    public Car()
    {
        Id = _count++;
    }
    public string Brand { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
    public decimal DailyPrice { get; set; }
    public FuelType Fuel { get; set; }
    public bool isMaintenance { get; set; } = false;
}
