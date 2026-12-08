namespace ConsoleApp2;

public class CurierDeliviry : Dilivery
{
    public string name {get; set;}
    string CurierName {get; set;}
    public double distance {get; set;}

    public CurierDeliviry(string CurierName, double distance)
    {
        this.distance = distance;
        this.CurierName = CurierName;
        this.name = "CurierDeliviry";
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