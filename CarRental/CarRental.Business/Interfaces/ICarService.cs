using CarRental.Business.DTOs.Car;

namespace CarRental.Business.Interfaces;

public interface ICarService
{
    List<GetCarDto> GetCars();
    void Add(CreateCarDto car);
    void Update(int id, UpdateCarDto car);
    void Delete(int id);
    GetCarDto GetByBrand(string brand);
}
