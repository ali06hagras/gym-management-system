using GYM_Management_System.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GYM_Management_System.Controllers
{
    public class PlanController : Controller
    {
        public async Task<IActionResult> Index()
        {
            using var _context = new GymDbContext();
            var plans = await _context.Plans.ToListAsync();
            return View(plans);
        }
    }
}
