using CarRental.Business.DTOs.Car;
using CarRental.Business.Exceptions;
using CarRental.Business.Interfaces;
using CarRental.Core.Entities;
using CarRental.Data.Contexts;

namespace CarRental.Business.Services;

public class CarService : ICarService
{
    public void Add(CreateCarDto car)
    {
        if(car.Brand.Trim() is null)
        {
            throw new ValidationException("Brand is required");
        }
        if(car.Model.Trim() is null)
        {
            throw new ValidationException("Model is required");
        }
        Car new_car = new()
        {
            Brand = car.Brand,
            Model = car.Model,
            Year = car.Year,
            DailyPrice = car.DailyPrice,
            Fuel = car.Fuel
        };
        CarRentalContext.Cars.Add(new_car);
    }

    public void Delete(int id)
    {
        Car car = CarRentalContext.Cars.Where(c => c.Id == id).First();
        CarRentalContext.Cars.Remove(car);
    }

    public GetCarDto GetByBrand(string brand)
    {
        throw new NotImplementedException();
    }

    public List<GetCarDto> GetCars()
    {
        return CarRentalContext.Cars.Select(c => new GetCarDto
        {
            Id = c.Id,
            Brand = c.Brand,
            Model = c.Model,
            Year = c.Year,
            DailyPrice = c.DailyPrice,
            Fuel = c.Fuel,
            isMaintenance=c.isMaintenance
        }).ToList();
    }

    public void Update(int id, UpdateCarDto car)
    {
        Car currentCar = CarRentalContext.Cars.Where(c => c.Id == id).First();
        //Car car1 = new()
        //{
        //    DailyPrice = currentCar.DailyPrice,
        //    isMaintenance =currentCar.isMaintenance,
        //};
        currentCar.DailyPrice = car.DailyPrice;
        currentCar.isMaintenance = car.isMaintenance;
        Console.WriteLine("deyisiklik oldu");

    }

    public List<Car> SearchByBrand(string searchBrand)
    {
        return CarRentalContext.Cars.Where(c => c.Brand.ToUpper() == searchBrand.ToUpper()).ToList();
    }
}
