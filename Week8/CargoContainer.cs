namespace Week8;

public class CargoContainer<T> where T : DeliveryItem
{
    private List<T> _items = new();
    
    public void AddItem(T item)
    {
        _items.Add(item);
    }

    public double GetTotalCost()
    {
        double totalCosts = 0;
        foreach (var item in _items)
        {
            double cots = item.CalculateCost();
            totalCosts += cots;
        }

        return totalCosts;
    }
}