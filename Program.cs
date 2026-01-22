using System.Linq;
namespace Homework14;

internal class Program
{
    static void Main(string[] args)
    {
        List<Phone> phones = new List<Phone>() 
        { 
            new Phone("iPhone 14","Apple",1000, new DateTime(2022, 9, 16)),
            new Phone("Galaxy S23","Samsung",100, new DateTime(2023, 2, 1)),
            new Phone("Xiaomi Redmi Note 12","Xiaomi",450, new DateTime(2023, 3, 30)),
            new Phone("iPhone 12","Apple",1200, new DateTime(2023, 1, 30)),
            new Phone("Galaxy S","Samsung",90, new DateTime(2023, 5, 15)),
            new Phone("iPhone 16","Apple",590, new DateTime(2023, 2, 6))
        };

        var countPhones = (from p in phones select p).Count();
        Console.WriteLine(countPhones);

        var countPhones2 = (from p in phones where p.Price >100 select p).Count();
        Console.WriteLine(countPhones2);

        var countPhones3 = (from p in phones where p.Price > 400 && p.Price < 700 select p).Count();
        Console.WriteLine(countPhones3);

        var countPhonesProducer = phones.Count(p => p.Producer == "Apple");
        Console.WriteLine(countPhonesProducer);

        //var minPricePhone = (from phone in phones select phone.Price).Min();
        //Console.WriteLine(minPricePhone);

        //var maxPricePhone = phones.Max(p =>  p.Price);
        //Console.WriteLine(maxPricePhone);


        var minPricePhone = phones.OrderBy(p => p.Price).First();
        Console.WriteLine(minPricePhone);

        var maxPricePhone = phones.OrderByDescending(p => p.Price).First();
        Console.WriteLine(maxPricePhone);

        var oldestPhone = phones.OrderBy(p => p.ReleaseDate).First();
        Console.WriteLine(oldestPhone);

        var newestPhone = phones.OrderByDescending(p => p.ReleaseDate).First();
        Console.WriteLine(newestPhone);

        var avgPrice = phones.Average(p => p.Price);
        Console.WriteLine(avgPrice);
    }
}
