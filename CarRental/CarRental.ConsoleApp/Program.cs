using CarRental.ConsoleApp.Enums;
using CarRental.ConsoleApp.Helpers;

Console.WriteLine("Hello, World!");

while (true)
{
    Console.ForegroundColor = ConsoleColor.DarkBlue;
    Console.WriteLine("Birini secin:");
    Console.WriteLine("1.Avtomobiller");
    Console.WriteLine("2.Musteriler");
    Console.WriteLine("3.Icare");
    Console.WriteLine("4.Hesabatlar");
    Console.WriteLine("0.Cixis");

    int menu;
    bool result = int.TryParse(Console.ReadLine(), out menu);
    Console.ResetColor();

    if (result)
    {
        switch (menu)
        {
            case (int)Menu.Car:
                Navigation.CarOptions();
                break;
            case (int)Menu.Customer:
                Console.WriteLine("Customer");
                break;
            case (int)Menu.Rental:
                Console.WriteLine("Rental");
                break;
            case (int)Menu.Report:
                Console.WriteLine("Report");
                break;
            case (int)Menu.Exit:
                Console.WriteLine("Exit");
                Environment.Exit(0);
                break;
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