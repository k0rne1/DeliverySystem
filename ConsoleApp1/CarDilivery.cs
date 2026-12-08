namespace ConsoleApp2;

public class CarDelivery : Dilivery
{
    public string mark {get; set;}
    public string name {get; set;}
    public double distance {get; set;}

    public CarDelivery(string mark ,double distance)
    {
        this.distance = distance;
        this.mark = mark;
        this.name = "CarDelivery";
    }
    public void CalculatePrice(double distance)
    {
        distance += 200;
        Console.WriteLine(distance*=30 );
    }
    public void Delivery()
    {
        Console.WriteLine("do");
    }
}