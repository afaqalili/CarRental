using CarRental.Business.DTOs.Car;
using CarRental.Business.Services;
using CarRental.ConsoleApp.Controllers;
using CarRental.ConsoleApp.Enums;
using CarRental.Core.Entities;
using CarRental.Core.Enums;
using CarRental.Data.Contexts;

namespace CarRental.ConsoleApp.Helpers;

internal static partial class Navigation
{
    public static void CarOptions()
    {
        CarController carController = new CarController();
        CarService carService = new CarService();
        while (true)
        {
            Console.WriteLine("Avtomobil menyusu:");
            Console.WriteLine("1. Siyahi");
            Console.WriteLine("2. Yarat");
            Console.WriteLine("3. Deyis");
            Console.WriteLine("4. Sil");
            Console.WriteLine("5. Axtaris (Marka)");
            Console.WriteLine("0. Cixis");

            int menu;
            bool result = int.TryParse(Console.ReadLine(), out menu);
            Console.ResetColor();

            if (result)
            {
                switch (menu)
                {
                    case (int)CarMenu.List:
                        Console.WriteLine("Avtomobil siyahisi:");
                        carController.GetAll();
                        break;
                    case (int)CarMenu.Add:
                        Console.WriteLine("Marka daxil edin:");
                        string? brand = Console.ReadLine();

                        Console.WriteLine("Model daxil edin:");
                        string? model = Console.ReadLine();

                    year: Console.WriteLine("il daxil edin:");
                        int year;
                        result = int.TryParse(Console.ReadLine(), out year);
                        if (!result)
                        {
                            Console.WriteLine("il melumatini duzgun daxil edin!");
                            goto year;
                        }
                        if (year < 1950 || year > DateTime.Now.Year)
                        {
                            Console.WriteLine("Kecerli il daxil edin!");
                            goto year;
                        }

                    price: Console.WriteLine("Gunluk qiymet daxil edin:");
                        decimal price;
                        result = decimal.TryParse(Console.ReadLine(), out price);
                        if (!result)
                        {
                            Console.WriteLine("Qiymet melumatini duzgun daxil edin!");
                            goto price;
                        }

                    fuel: Console.WriteLine("Yanacaq novu secin:");
                        var count = 1;
                        foreach (var item in Enum.GetNames<FuelType>())
                        {
                            Console.WriteLine(count + "-" + item);
                            count++;
                        }
                        int fuel;
                        result = int.TryParse(Console.ReadLine(), out fuel);
                        if (!result)
                        {
                            Console.WriteLine("Duzgun yanacaq novu secin!");
                            goto fuel;
                        }
                        if (fuel < 1 || fuel > 4)
                        {
                            Console.WriteLine("Verilmis yanacaq novu secin");
                            goto fuel;
                        }
                        carController.Add(brand, model, year, price, fuel);
                        Console.WriteLine("Avtomobil elave olundu");
                        Console.WriteLine("------------------");
                        break;

                        //Update


                    case (int)CarMenu.Update:
                    currentid: Console.WriteLine("Deyismek istediyiniz id'ni daxil edin:");
                        int currentid;
                        result = int.TryParse(Console.ReadLine(), out currentid);
                        if (currentid > CarRentalContext.Cars.Count || currentid == 0)
                        {
                            Console.WriteLine("Deyisecek id'ni dogru daxil edin!");
                            goto currentid;
                        }
                        Console.WriteLine("Yeni gunluk qiymet daxil edin:");
                        //decimal new_dailyPrice = Console.ReadLine();
                        decimal new_dailyPrice;
                        result = decimal.TryParse(Console.ReadLine(), out new_dailyPrice);
                        Console.WriteLine("Temirde olub olmadigini daxil edin:");
                        Console.WriteLine("Eger Truedursa 1 secin");
                        Console.WriteLine("Eger Falsedirse 2 secin");
                        int new_isMaintenance;
                        result = int.TryParse(Console.ReadLine(), out new_isMaintenance);
                        UpdateCarDto updateCarDto = new()
                        { 
                            DailyPrice=new_dailyPrice,
                            isMaintenance= new_isMaintenance == 1 ? true : false

                        };

                        carService.Update(currentid,updateCarDto);
                        break;
                    case (int)CarMenu.Delete:
                    id: Console.WriteLine("Silmek istediyiniz id'ni daxil edin:");
                        int id;
                        result = int.TryParse(Console.ReadLine(), out id);
                        if (id > CarRentalContext.Cars.Count || id == 0)
                        {
                            Console.WriteLine("Silinecek id'ni dogru daxil edin!");
                            goto id;
                        }
                        carService.Delete(id);
                        break;
                    case (int)CarMenu.Search:
                        Console.WriteLine("Axtarmaq istediyiniz brand'i daxil edin:");
                        string? searchBrand = Console.ReadLine();
                        List<Car> res = carService.SearchByBrand(searchBrand);
                        if (res.Count == 0)
                        {
                            Console.WriteLine("Avtomobil tapilmadi.");
                        }
                        foreach (var car in res)
                        {
                            Console.WriteLine($"Id: {car.Id}; Brand: {car.Brand}; Model: {car.Model}: Year: {car.Year}; Fuel Type: {car.Fuel}");
                        }
                        break;
                    case (int)CarMenu.Exit:
                        Console.WriteLine("Exit");
                        return;
                    default:
                        Console.WriteLine("Menyuya uygun eded secin.");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Zehmet olmasa formata uygun secin!");
            }
        }
    }
}
