using CarRental.Core.Enums;
using Microsoft.VisualBasic.FileIO;

namespace CarRental.Business.DTOs.Car;

public class GetCarDto
{
    public int Id { get; set; }
    public string Brand { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
    public decimal DailyPrice { get; set; }
    public FuelType Fuel { get; set; }
    public bool isMaintenance { get; set; }
}
