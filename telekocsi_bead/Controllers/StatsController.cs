using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using telekocsi_bead.Data;

namespace telekocsi_bead.Controllers
{
    [Authorize]
    public class StatsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public StatsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Stats/UserLine?from=2026-01-01&to=2026-01-31
        public async Task<IActionResult> UserLine(DateTime? from, DateTime? to)
        {
            var user = await _userManager.GetUserAsync(User);

            var start = from ?? DateTime.Today.AddDays(-30);
            var end = to ?? DateTime.Today;

            // napi bontás: dátum -> foglalások száma
            var data = await _context.Reservations
                .Where(r => r.UserId == user!.Id && r.CreatedAt.Date >= start.Date && r.CreatedAt.Date <= end.Date)
                .GroupBy(r => r.CreatedAt.Date)
                .Select(g => new { Day = g.Key, Count = g.Count() })
                .OrderBy(x => x.Day)
                .ToListAsync();

            ViewBag.From = start.ToString("yyyy-MM-dd");
            ViewBag.To = end.ToString("yyyy-MM-dd");

            // a view-nek átadjuk JSON kompatibilis listaként
            ViewBag.Labels = data.Select(x => x.Day.ToString("yyyy-MM-dd")).ToArray();
            ViewBag.Values = data.Select(x => x.Count).ToArray();

            return View();
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminPie(DateTime? from, DateTime? to, int? fromLocationId, int? toLocationId)
        {
            // alap intervallum: utolsó 30 nap
            var fromDate = (from ?? DateTime.Today.AddDays(-30)).Date;
            var toDate = (to ?? DateTime.Today).Date;
            var toExclusive = toDate.AddDays(1);

            // dropdownok
            var locations = await _context.Locations.OrderBy(l => l.Name).ToListAsync();
            ViewBag.FromLocationId = new SelectList(locations, "Id", "Name", fromLocationId);
            ViewBag.ToLocationId = new SelectList(locations, "Id", "Name", toLocationId);

            ViewBag.From = fromDate.ToString("yyyy-MM-dd");
            ViewBag.To = toDate.ToString("yyyy-MM-dd");

            // lekérdezés: foglalások + ride + helyek
            var q = _context.Reservations
                .Include(r => r.Ride)
                    .ThenInclude(x => x!.FromLocation)
                .Include(r => r.Ride)
                    .ThenInclude(x => x!.ToLocation)
                .Where(r => r.Ride != null)
                .Where(r => r.Ride!.DepartureTime >= fromDate && r.Ride.DepartureTime < toExclusive)
                .AsQueryable();

            if (fromLocationId.HasValue)
                q = q.Where(r => r.Ride!.FromLocationId == fromLocationId.Value);

            if (toLocationId.HasValue)
                q = q.Where(r => r.Ride!.ToLocationId == toLocationId.Value);

            // bontás: járatonként (RideId)
            var data = await q
                .GroupBy(r => new
                {
                    r.RideId,
                    From = r.Ride!.FromLocation!.Name,
                    To = r.Ride!.ToLocation!.Name,
                    Dep = r.Ride!.DepartureTime
                })
                .Select(g => new
                {
                    Label = $"{g.Key.From}→{g.Key.To} ({g.Key.Dep:MM-dd HH:mm})",
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .Take(10) // ne legyen 100 szelet, max 10
                .ToListAsync();

            ViewBag.LabelsJson = JsonSerializer.Serialize(data.Select(x => x.Label).ToList());
            ViewBag.ValuesJson = JsonSerializer.Serialize(data.Select(x => x.Count).ToList());

            return View();
        }
    }
}
