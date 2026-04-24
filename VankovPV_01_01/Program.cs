using VankovPV_01_01;


Car.ClearCollection();

var car1 = new Car(1000000, 2, 5);
var Car2 = new Car(800000, 0, 10);
var Car3 = new CarPdd(1200000, 3, 4, 15000);
var Car4 = new CarPdd(900000, 1, 7, 7000);

car1.AddToCollection();
Car2.AddToCollection();
Car3.AddToCollection();
Car4.AddToCollection();

Console.WriteLine("Созданные объекты:");
foreach (var item in Car.GetAll())
{
    Console.WriteLine(item.GetInfo());
}

Console.WriteLine();
Console.WriteLine($"Среднее значение Q в коллекции: {Car.GetAverageQuality():F2}");

Console.WriteLine();
Console.WriteLine("Удаляем объект с индексом 1");
Car.RemoveAt(1);

foreach (var item in Car.GetAll())
{
    Console.WriteLine(item.GetInfo());
}

Console.WriteLine();
Console.WriteLine("Удаляем объекты с индексами 0 и 1");
Car.RemoveAt(0, 1);

foreach (var item in Car.GetAll())
{
    Console.WriteLine(item.GetInfo());
}

Console.WriteLine();
Console.WriteLine($"Среднее значение Q в коллекции после удаления: {Car.GetAverageQuality():F2}");