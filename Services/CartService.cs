public class CartService : ICartService
{
    // Store carts in memory (in a real app, this would be a database)
    private readonly Dictionary<string, Dictionary<string, ItemDetails>> _carts = new();
    public ResponseDetails UpdateCart(string cartId, string itemName, double price, int newQuantity)
    {
        string itemKey = $"{itemName}_{price}";
        if (!_carts.TryGetValue(cartId, out var cart))
        {
            // Item already exists, update quantity
            return new ResponseDetails
            {
                isSuccess = false,
                message = $"Cart {cartId} does not exist"
            };
        }

        if (cart.TryGetValue(itemKey, out var existingItem))
        {
            existingItem.quantity += newQuantity;
        }
        else
        {
            cart[itemKey] = new ItemDetails
            {
                itemName = itemName,
                price = price,
                quantity = newQuantity
            };
        }

        return new ResponseDetails
        {
            isSuccess = true,
            message = $"Successfully updated cart with item {itemKey}",
            cart = cart
        };
    }

    public ResponseDetails GetCart(string cartId)
    {
        ResponseDetails response = new ResponseDetails
        {
            isSuccess = false,
            message = "Cart not found"

        };
        if (!_carts.TryGetValue(cartId, out var cart))
        {
            return response;
        }
        ;

        response.isSuccess = true;
        response.message = $"Successfully found cart {cartId}";
        response.cart = cart;

        return response;
    }

    public ResponseDetails CreateCart(string cartId)
    {
        if (_carts.ContainsKey(cartId))
        {
            Console.WriteLine("Contains cartId");
            return new ResponseDetails
            {
                isSuccess = false,
                message = $"Cart {cartId} already exists"
            };
        }

        Dictionary<string, ItemDetails> cart = new();
        _carts[cartId] = cart;

        return new ResponseDetails
        {
            isSuccess = true,
            message = $"Successfully created cart",
            cart = cart,
        };
    }
}