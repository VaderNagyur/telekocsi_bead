using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using telekocsi_bead.Data;
using telekocsi_bead.Models;

namespace telekocsi_bead.Controllers
{
    [Authorize] // csak bejelentkezve lehessen foglalni
    public class ReservationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ReservationsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Reservations/Create?rideId=5
        public async Task<IActionResult> Create(int rideId)
        {
            var ride = await _context.Rides
                .Include(r => r.FromLocation)
                .Include(r => r.ToLocation)
                .Include(r => r.Car)
                .Include(r => r.Reservations)
                .FirstOrDefaultAsync(r => r.Id == rideId);

            if (ride == null) return NotFound();

            var booked = ride.Reservations.Sum(x => x.Seats);
            var free = ride.Car.SeatsTotal - booked;

            if (free <= 0)
            {
                TempData["Error"] = "Erre a járatra már nincs szabad hely.";
                return RedirectToAction("Index", "Search");
            }

            

            var user = await _userManager.GetUserAsync(User);

            var vm = new ReservationCreateVM
            {
                RideId = ride.Id,
                RouteText = $"{ride.FromLocation!.Name} → {ride.ToLocation!.Name}",
                DepartureTime = ride.DepartureTime,
                FreeSeats = free,
                Name = user?.UserName ?? "",
                Email = user?.Email ?? "",
                Seats = 1
            };

            var pricePerKm = await _context.AppSettings
           .Select(x => x.PricePerKm)
           .FirstOrDefaultAsync();

            if (pricePerKm == 0)
                pricePerKm = 100;

            vm.Price = ride.DistanceKm * pricePerKm;
            vm.PricePerKm = pricePerKm;

            return View(vm);
        }

        // POST: /Reservations/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReservationCreateVM vm)
        {
            var ride = await _context.Rides
                .Include(r => r.Car)
                .Include(r => r.Reservations)
                .FirstOrDefaultAsync(r => r.Id == vm.RideId);

            if (ride == null) return NotFound();

            var booked = ride.Reservations.Sum(x => x.Seats);
            var free = ride.Car!.SeatsTotal - booked;

            if (vm.Seats > free)
                ModelState.AddModelError("", $"Nincs elég szabad hely. Elérhető: {free}.");

            if (!ModelState.IsValid)
            {
                // visszatöltjük az infókat a view-hoz
                vm.FreeSeats = free;
                vm.DepartureTime = ride.DepartureTime;


                // route texthez kell a két hely név
                var fullRide = await _context.Rides
                    .Include(r => r.FromLocation)
                    .Include(r => r.ToLocation)
                    .FirstAsync(r => r.Id == vm.RideId);

                vm.RouteText = $"{fullRide.FromLocation!.Name} → {fullRide.ToLocation!.Name}";
                return View(vm);
            }

            var user = await _userManager.GetUserAsync(User);

            var reservation = new Reservation
            {
                RideId = vm.RideId,
                UserId = user!.Id,
                Name = vm.Name,
                Email = vm.Email,
                Phone = vm.Phone,
                Seats = vm.Seats,
                CreatedAt = DateTime.Now
            };

            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Foglalás sikeres!";
            return RedirectToAction("My");
        }

        public async Task<IActionResult> My()
        {
            var user = await _userManager.GetUserAsync(User);

            var my = await _context.Reservations
                .Where(r => r.UserId == user!.Id)
                .Include(r => r.Ride)
                    .ThenInclude(x => x!.FromLocation)
                .Include(r => r.Ride)
                    .ThenInclude(x => x!.ToLocation)
                .Include(r => r.Ride)
                    .ThenInclude(x => x!.Car)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            var pricePerKm = await _context.AppSettings.Select(x => x.PricePerKm).FirstOrDefaultAsync();
            ViewBag.PricePerKm = pricePerKm;

            return View(my);
        }
    }
}
