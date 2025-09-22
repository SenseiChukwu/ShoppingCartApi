public class Calculator: ICalculatorService
{
    public double CalculateTotal(Dictionary<string, ItemDetails> cart)
    {
        
        double total = 0;
        foreach (var item in cart)
        {
            double itemPrice = item.Value.price;
            int itemQuantity = item.Value.quantity;
            total += itemPrice * itemQuantity;
        }

        return total;
    }
}