using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using telekocsi_bead.Data;

namespace telekocsi_bead.Controllers
{
    public class SearchController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SearchController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Search
        public async Task<IActionResult> Index()
        {
            await FillDropdowns();
            return View();
        }

        // POST: /Search/Results
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Results(int fromLocationId, int toLocationId, DateTime? date)
        {
            if (fromLocationId == toLocationId)
            {
                ModelState.AddModelError("", "Az indulási és érkezési hely nem lehet ugyanaz.");
                await FillDropdowns(fromLocationId, toLocationId);
                return View("Index");
            }

            var query = _context.Rides
                .Include(r => r.FromLocation)
                .Include(r => r.ToLocation)
                .Include(r => r.Car)
                .Include(r => r.Reservations)
                .AsQueryable();

            // csak jövőbeli járatok
            query = query.Where(r => r.DepartureTime >= DateTime.Now);

            // helyszín szűrés
            query = query.Where(r => r.FromLocationId == fromLocationId && r.ToLocationId == toLocationId);

            // opcionális dátum szűrés (csak a nap számít)
            if (date.HasValue)
            {
                var d = date.Value.Date;
                var next = d.AddDays(1);
                query = query.Where(r => r.DepartureTime >= d && r.DepartureTime < next);
            }

            var rides = await query
                .OrderBy(r => r.DepartureTime)
                .ToListAsync();

            // ViewBag-ben átadjuk, hogy a Results oldalon is ki tudjuk írni a választott útvonalat
            ViewBag.FromName = (await _context.Locations.FindAsync(fromLocationId))?.Name ?? "";
            ViewBag.ToName = (await _context.Locations.FindAsync(toLocationId))?.Name ?? "";
            ViewBag.Date = date?.ToString("yyyy-MM-dd");
            ViewBag.PricePerKm = await _context.AppSettings.Select(x => x.PricePerKm).FirstOrDefaultAsync();

            return View(rides);
        }

        private async Task FillDropdowns(int? fromId = null, int? toId = null)
        {
            var locations = await _context.Locations.OrderBy(l => l.Name).ToListAsync();
            ViewBag.FromLocationId = new SelectList(locations, "Id", "Name", fromId);
            ViewBag.ToLocationId = new SelectList(locations, "Id", "Name", toId);
        }
    }
}
