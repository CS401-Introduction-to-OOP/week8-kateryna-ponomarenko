namespace Week8;

public class Letter : DeliveryItem
{
    public Letter(string trakingNumber, double weight) : base(trakingNumber, weight){}

    public override double CalculateCost()
    {
        double cost = 15 + Weight * 10;
        return cost;
    }
}