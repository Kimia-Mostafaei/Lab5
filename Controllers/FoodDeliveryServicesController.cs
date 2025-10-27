using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lab5.Data;
using Lab5.Models;

namespace Lab5.Controllers
{
    public class FoodDeliveryServicesController : Controller
    {
        private readonly DealsFinderDbContext _context;

        public FoodDeliveryServicesController(DealsFinderDbContext context)
        {
            _context = context;
        }

        // GET: FoodDeliveryServices
        public async Task<IActionResult> Index()
        {
            return View(await _context.FoodDeliveryServices.ToListAsync());
        }

        // GET: FoodDeliveryServices/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var service = await _context.FoodDeliveryServices
                .FirstOrDefaultAsync(m => m.Id == id);
            if (service == null)
            {
                return NotFound();
            }

            return View(service);
        }
    }
}