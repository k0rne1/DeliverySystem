using ConsoleApp1;
using ConsoleApp2;

List <Dilivery> object1 = new List<Dilivery>()
{
    new CarDelivery("BMW",10),
    new CurierDeliviry("Anton",10),
    new DronDilivery(10,10)
};
DronDilivery dron  = new DronDilivery(100,10);
Console.WriteLine(dron.name);
dron.CalculatePrice(10);
dron.Delivery();
CarDelivery car = new CarDelivery("BMW",10);
Console.WriteLine(car.name);
car.CalculatePrice(10);
car.Delivery();
CurierDeliviry curier = new CurierDeliviry("Anton",10);
Console.WriteLine(curier.name);
curier.CalculatePrice(10);
curier.Delivery();

