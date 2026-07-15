using LazyTravel.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LazyTravel.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TravelGroupsController : Controller
    {
        private readonly LazyTravelContext _context;

        public TravelGroupsController(LazyTravelContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var groups = await _context.TravelGroups
                .Include(g => g.OwnerMember)
                .Where(g => g.IsDelete == false)
                .OrderByDescending(g => g.CreatedAt)
                .ToListAsync();

            return View(groups);
        }
    }
}
