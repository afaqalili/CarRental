using CarRental.Core.Entities;
using CarRental.Core.Enums;

namespace CarRental.Data.Contexts;

public static class CarRentalContext
{
    public static List<Car> Cars { get; set; } = new List<Car>()
    {
        new Car ()
{
    Brand= "Bmw",
    Model ="M5",
    Year= 2020,
    DailyPrice = 150,
    Fuel = FuelType.Hybrid


},
new Car ()
{
    Brand= "Bmw",
    Model ="M52",
    Year= 2020,
    DailyPrice = 170,
    Fuel = FuelType.Hybrid

},
new Car()
    {
        Brand = "Mercedes",
    Model = "ecl",
    Year = 2020,
    DailyPrice = 270,
    Fuel = FuelType.Diesel

    }
    };



    public static List<Customer> Customers { get; set; } = new List<Customer>();
    public static List<Rental> Rentals { get; set; } = new List<Rental>();
}

