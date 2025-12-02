using Microsoft.AspNetCore.Mvc;
using SubscriptionBillingAPI.Data;
using System.Linq;

namespace SubscriptionBillingAPI.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductsController : ControllerBase   // ✅ FIX HERE
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetProducts()
        {
            var products = _context.Products
                .Where(p => p.IsActive)
                .ToList();

            return Ok(products);   // ✅ Ab error nahi aayega
        }
    }
}
