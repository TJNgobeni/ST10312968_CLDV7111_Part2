using EventEase.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventEase.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        public HomeController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            ViewData["VenueCount"] = await _context.Venues.CountAsync();
            ViewData["EventCount"] = await _context.Events.CountAsync();
            ViewData["BookingCount"] = await _context.Bookings.CountAsync();
            ViewData["RecentBookings"] = await _context.Bookings
                .Include(b => b.Venue).Include(b => b.Event)
                .OrderByDescending(b => b.CreatedOn).Take(5).ToListAsync();
            return View();
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View();
    }
}
