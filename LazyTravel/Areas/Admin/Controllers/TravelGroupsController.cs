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
            var activeGroups = await _context.TravelGroups
                .Include(g => g.OwnerMember)
                .Where(g => g.IsDelete == false)
                .OrderByDescending(g => g.CreatedAt)
                .ToListAsync();

            var deletedGroups = await _context.TravelGroups
                .Include(g => g.OwnerMember)
                .Where(g => g.IsDelete == true)
                .OrderByDescending(g => g.UpdatedAt)
                .ToListAsync();

            ViewBag.DeletedGroups = deletedGroups;

            return View(activeGroups);
        }

        public async Task<IActionResult> Details(int id)
        {
            var group = await _context.TravelGroups
                .Include(g => g.OwnerMember)
                .Include(g => g.GroupMembers)
                    .ThenInclude(gm => gm.Member)
                .FirstOrDefaultAsync(g => g.GroupId == id);

            if (group == null)
            {
                return NotFound();
            }

            return View(group);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var group = await _context.TravelGroups
                .FirstOrDefaultAsync(g => g.GroupId == id);

            if (group == null)
            {
                return NotFound();
            }

            // 只有異常審核狀態才允許後台軟刪除
            if (group.ReviewStatus != "檢舉審核中" &&
                group.ReviewStatus != "已下架" &&
                group.ReviewStatus != "違規")
            {
                TempData["ErrorMessage"] = "只有檢舉或異常狀態的揪團可以刪除。";
                return RedirectToAction(nameof(Index));
            }

            group.IsDelete = true;
            group.IsPublic = false;
            group.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "揪團已移至已刪除清單。";
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(int id)
        {
            var group = await _context.TravelGroups
                .FirstOrDefaultAsync(g => g.GroupId == id);

            if (group == null)
            {
                return NotFound();
            }

            group.IsDelete = false;
            group.IsPublic = true;
            group.ReviewStatus = "正常";
            group.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "揪團已還原至正常清單。";
            return RedirectToAction(nameof(Index));
        }
    }
}