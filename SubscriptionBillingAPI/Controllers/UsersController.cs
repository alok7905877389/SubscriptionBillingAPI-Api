using Microsoft.AspNetCore.Mvc;
using SubscriptionBillingAPI.Data;
using SubscriptionBillingAPI.Models;
using System.Linq;

namespace SubscriptionBillingAPI.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Register(User user)
        {
            var exists = _context.Users.Any(u => u.Email == user.Email);

            if (exists)
            {
                return base.BadRequest("Email already exists"); // ✅ FIX
            }

            _context.Users.Add(user);
            _context.SaveChanges();

            return Ok(user);
        }
    }
}
