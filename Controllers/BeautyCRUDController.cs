using BeautyBudde.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeautyBudde.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BeautyCRUDController : ControllerBase
    {
        private readonly BeautyBuddeContext _context;

        public BeautyCRUDController(BeautyBuddeContext context)
        {
            _context = context;
        }

        //count api 
        // GET: api/BeautyCRUD/users/count
        [HttpGet("users/count")]
        public async Task<ActionResult<int>> GetUsersCount()
        {
            var count = await _context.Users.CountAsync();
            return Ok(new { totalUsers = count });
        }

        // GET: api/BeautyCRUD/products/count
        [HttpGet("products/count")]
        public async Task<ActionResult<int>> GetProductsCount()
        {
            var count = await _context.Products.CountAsync();
            return Ok(new { totalProducts = count });
        }

        // GET: api/BeautyCRUD/orders/count
        [HttpGet("orders/count")]
        public async Task<ActionResult<int>> GetOrdersCount()
        {
            var count = await _context.Orders.CountAsync();
            return Ok(new { totalOrders = count });
        }

        // GET: api/BeautyCRUD/reviews/count
        [HttpGet("reviews/count")]
        public async Task<ActionResult<int>> GetReviewsCount()
        {
            var count = await _context.Reviews.CountAsync();
            return Ok(new { totalReviews = count });
        }







        // GET: api/BeautyCRUD/products
        [HttpGet("products")]
        public async Task<ActionResult<List<Product>>> GetProducts()
        {
            var data = await _context.Products.ToListAsync();
            return Ok(data);
        }

        // POST: api/BeautyCRUD/products
        [HttpPost("products")]
        public async Task<ActionResult<Product>> CreateProduct(Product product)
        {
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            return Ok(product);
        }

        // DELETE: api/BeautyCRUD/products/{id}
        [HttpDelete("products/{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound(new { message = "Product not found" });
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Product deleted successfully" });
        }


        // PUT: api/BeautyCRUD/products/{id}
        [HttpPut("products/{id}")]
        public async Task<IActionResult> UpdateProduct(int id, Product updatedProduct)
        {
            if (id != updatedProduct.ProductId)
            {
                return BadRequest(new { message = "Product ID mismatch" });
            }

            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound(new { message = "Product not found" });
            }

            // Update fields
            product.ProductName = updatedProduct.ProductName;
            product.Description = updatedProduct.Description;
            product.Price = updatedProduct.Price;
            product.Stock = updatedProduct.Stock;
            product.Category = updatedProduct.Category;
            product.Status = updatedProduct.Status;

            _context.Products.Update(product);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Product updated successfully", product });
        }

        // GET: api/BeautyCRUD/products/{id}
        [HttpGet("products/{id}")]
        public async Task<ActionResult<Product>> GetProductById(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound(new { message = "Product not found" });
            }

            return Ok(product);
        }








        // POST: api/BeautyCRUD/users
        [HttpPost("users")]
        public async Task<ActionResult<User>> CreateUser(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return Ok(user);
        }

        // GET: api/BeautyCRUD/users
        [HttpGet("users")]
        public async Task<ActionResult<List<User>>> GetUsers()
        {
            var users = await _context.Users.ToListAsync();
            return Ok(users);
        }

        // GET: api/BeautyCRUD/users/{email}
        [HttpGet("users/{email}")]
        public async Task<ActionResult<User>> GetUserByEmail(string email)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            return Ok(user);
        }






        // DELETE: api/BeautyCRUD/users/{id}
        [HttpDelete("users/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "User deleted successfully" });
        }

        // PATCH: api/BeautyCRUD/users/{id}/role
        [HttpPatch("users/{id}/role")]
        public async Task<IActionResult> UpdateUserRole(int id, [FromBody] string role)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            user.Role = role; // Update only role
            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "User role updated successfully", user });
        }


        // POST: api/BeautyCRUD/reviews
        [HttpPost("reviews")]
        public async Task<ActionResult<Review>> CreateReview([FromBody] Review review)
        {
            if (review == null)
            {
                return BadRequest(new { message = "Invalid review data" });
            }

            await _context.Reviews.AddAsync(review);
            await _context.SaveChangesAsync();

            return Ok(review);
        }

        // GET: api/BeautyCRUD/reviews
        [HttpGet("reviews")]
        public async Task<ActionResult<List<Review>>> GetReviews()
        {
            var reviews = await _context.Reviews.ToListAsync();
            return Ok(reviews);
        }




        // POST: api/BeautyCRUD/cart
        [HttpPost("cart")]
        public async Task<ActionResult<Cart>> CreateCart(Cart cart)
        {
            await _context.Carts.AddAsync(cart);
            await _context.SaveChangesAsync();
            return Ok(cart);
        }

        // GET: api/BeautyCRUD/cart
        [HttpGet("cart")]
        public async Task<ActionResult<List<Cart>>> GetCart()
        {
            return Ok(await _context.Carts.ToListAsync());
        }



        // PUT: api/BeautyCRUD/cart/5
        [HttpPut("cart/{id}")]
        public async Task<IActionResult> UpdateCartItem(int id, [FromBody] Cart updatedItem)
        {
            if (id != updatedItem.CartId) return BadRequest();

            var cartItem = await _context.Carts.FindAsync(id);
            if (cartItem == null) return NotFound();

            // Update fields
            cartItem.Quantity = updatedItem.Quantity;
            cartItem.UnitPrice = updatedItem.UnitPrice;
            cartItem.TotalPrice = updatedItem.TotalPrice;
            cartItem.ProductName = updatedItem.ProductName;
            cartItem.ProductImageUrl = updatedItem.ProductImageUrl;
            cartItem.Email = updatedItem.Email;

            _context.Entry(cartItem).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/BeautyCRUD/cart/5
        [HttpDelete("cart/{id}")]
        public async Task<IActionResult> DeleteCartItem(int id)
        {
            var cartItem = await _context.Carts.FindAsync(id);
            if (cartItem == null) return NotFound();

            _context.Carts.Remove(cartItem);
            await _context.SaveChangesAsync();

            return NoContent();
        }








    }
}
