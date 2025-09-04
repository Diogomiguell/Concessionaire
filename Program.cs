using System;
using System.Linq;
using Microsoft.EntityFrameworkCore.Storage;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        var separator = "----------------------";
        
        using (var db = new CarContext())
        {
            var cars = db.Cars.ToList();

            Console.WriteLine($"Total Cars: {db.Cars.Count()}\n");
            foreach (var car in cars)
            {
                Console.WriteLine($"Id: {car.Id}");
                Console.WriteLine($"Brand: {car.Brand}");
                Console.WriteLine($"Model: {car.Model}");
                Console.WriteLine($"Color: {car.Color}");
                Console.WriteLine($"Year: {car.Year}");
                Console.WriteLine($"Sold Date: {car.SoldDate.ToString("yyyy-MM-dd")}");
                Console.WriteLine(separator);
            }

            var whiteCars = db.Cars
                .Where(car => car.Color == "White")
                .ToList();

            Console.WriteLine($"Total White Cars: {whiteCars.Count()}\n");
            foreach (var whiteCar in whiteCars)
            {
                Console.WriteLine($"Id: {whiteCar.Id}");
                Console.WriteLine($"Brand: {whiteCar.Brand}");
                Console.WriteLine($"Model: {whiteCar.Model}");
                Console.WriteLine($"Color: {whiteCar.Color}");
                Console.WriteLine($"Year: {whiteCar.Year}");
                Console.WriteLine($"Sold Date: {whiteCar.SoldDate.ToString("yyyy-MM-dd")}");
                Console.WriteLine(separator);
            }
        }
    }
}