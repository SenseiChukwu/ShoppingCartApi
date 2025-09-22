using Microsoft.AspNetCore.Mvc;

namespace ShoppingCartApi.Controllers
{
    [ApiController]
    [Route("shop")]
    public class ShoppingCartController : ControllerBase
    {
        private readonly ICartService _cartService;
        private readonly ICalculatorService _calculatorService;
        public ShoppingCartController(ICartService cartService, ICalculatorService calculatorService)
        {
            _cartService = cartService;
            _calculatorService = calculatorService;
        }

        [HttpPost("addItem")]
        public ActionResult<string> AddItem([FromQuery] string cartId, [FromQuery] string itemName, [FromQuery] double price, [FromQuery] int quantity)
        {
            try
            {
                // Get or create cart
                ResponseDetails getCartResponse = _cartService.GetCart(cartId);
                Dictionary<string, ItemDetails>? cart;

                if (!getCartResponse.isSuccess || getCartResponse.cart == null)
                {
                    var createCartResponse = _cartService.CreateCart(cartId);
                    if (!createCartResponse.isSuccess || createCartResponse.cart == null)
                    {
                        throw new Exception($"Failed to create cart {cartId}");
                    }

                    cart = createCartResponse.cart;
                }
                else
                {
                    cart = getCartResponse.cart;
                }

                // Add item to cart
                ResponseDetails updateCartResponse = _cartService.UpdateCart(cartId, itemName, price, quantity);
                if (!updateCartResponse.isSuccess || updateCartResponse.cart == null)
                {
                    throw new Exception($"Failed to update cart with item {itemName}");
                }
                cart = updateCartResponse.cart;

                // Calculate total
                double total = _calculatorService.CalculateTotal(cart);
                Console.WriteLine($"Cart {cartId} total: {total}");
                return Ok($"Item added. Total: {total}");
            }
            catch (Exception e)
            {
                return BadRequest($"Failed with exception: {e}");
            }
        }

        [HttpGet("getTotal")]
        public ActionResult<string> GetTotal([FromQuery] string cartId)
        {
            Dictionary<string, ItemDetails> cart = new();
            try
            {
                ResponseDetails getCartResponse = _cartService.GetCart(cartId);
                if (!getCartResponse.isSuccess || getCartResponse.cart == null)
                {
                    throw new Exception($"Failed to retrieve cart {cartId}");
                }

                cart = getCartResponse.cart;
                double total = _calculatorService.CalculateTotal(cart);

                return Ok($"Total: {total}");
            }
            catch (Exception e)
            {
                return BadRequest($"Failed with exception: {e}");
            }
        }
    }
}
