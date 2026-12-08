namespace ConsoleApp2;

public interface Dilivery
{
    public string name {get; set;}
    
    
    public  void CalculatePrice(double distance);

    public void Delivery()
    {
        Console.WriteLine("do");
    }
    
}