namespace Week8;

public class Parcel : DeliveryItem
{
    public string Dimensions { get; private set; }

    public Parcel(string trakingNumber, double weight, string dimensions) : base(trakingNumber, weight)
    {
        Dimensions = dimensions;
    }

    public override double CalculateCost()
    {
        double cost = 50 + Weight * 25;
        return cost;
    }

    public override void PrintInfo()
    {
        base.PrintInfo();
        Console.WriteLine($" Dimensions is {Dimensions}");

    }
    
    
}