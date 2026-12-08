using ConsoleApp2;

namespace ConsoleApp1;

public class DronDilivery : Dilivery
{
    public string name {get; set;}
    public int speed {get; set;}
    public double distance {get; set;}

    public DronDilivery(int speed, double distance)
    {
        this.name = "DronDilivery";
        this.speed = speed;
        this.distance = distance;
    }

    public void CalculatePrice(double distance)
    {
        Console.WriteLine(distance*=50);
    }
    public void Delivery()
    {
        Console.WriteLine("do");
    }
}