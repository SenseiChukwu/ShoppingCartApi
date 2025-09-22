public interface ICartService
{
    ResponseDetails GetCart(string cartId);
    ResponseDetails CreateCart(string cartId);
    ResponseDetails UpdateCart(string cartId, string itemName, double price, int newQuantity);
}
