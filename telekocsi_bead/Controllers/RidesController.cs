using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Xml.Linq;
using telekocsi_bead.Data;
using telekocsi_bead.Models;

namespace telekocsi_bead.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RidesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RidesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Rides
        public async Task<IActionResult> Index()
        {
            var pricePerKm = await _context.AppSettings
                .Select(x => x.PricePerKm)
                .FirstOrDefaultAsync();

            if (pricePerKm == 0)
                pricePerKm = 100; // alapértelmezett

            ViewBag.PricePerKm = pricePerKm;

            var rides = await _context.Rides
                .Include(r => r.FromLocation)
                .Include(r => r.ToLocation)
                .Include(r => r.Car)
                .OrderBy(r => r.DepartureTime)
                .ToListAsync();

            return View(rides);
        }

        // GET: Rides/Create
        public async Task<IActionResult> Create()
        {
            await FillDropdowns();
            return View();
        }

        // POST: Rides/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Ride ride)
        {
            if (ride.FromLocationId == ride.ToLocationId)
                ModelState.AddModelError("", "Az indulási és érkezési hely nem lehet ugyanaz.");

            if (ModelState.IsValid)
            {
                _context.Add(ride);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await FillDropdowns(ride.FromLocationId, ride.ToLocationId, ride.CarId);
            return View(ride);
        }

        // GET: Rides/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var ride = await _context.Rides.FindAsync(id);
            if (ride == null) return NotFound();

            await FillDropdowns(ride.FromLocationId, ride.ToLocationId, ride.CarId);
            return View(ride);
        }

        // POST: Rides/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Ride ride)
        {
            if (id != ride.Id) return NotFound();

            if (ride.FromLocationId == ride.ToLocationId)
                ModelState.AddModelError("", "Az indulási és érkezési hely nem lehet ugyanaz.");

            if (ModelState.IsValid)
            {
                _context.Update(ride);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await FillDropdowns(ride.FromLocationId, ride.ToLocationId, ride.CarId);
            return View(ride);
        }

        // GET: Rides/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var ride = await _context.Rides
                .Include(r => r.FromLocation)
                .Include(r => r.ToLocation)
                .Include(r => r.Car)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (ride == null) return NotFound();
            return View(ride);
        }

        // POST: Rides/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ride = await _context.Rides.FindAsync(id);
            if (ride != null)
            {
                _context.Rides.Remove(ride);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task FillDropdowns(int? fromId = null, int? toId = null, int? carId = null)
        {
            var locations = await _context.Locations.OrderBy(l => l.Name).ToListAsync();
            var cars = await _context.Cars.OrderBy(c => c.Brand).ThenBy(c => c.Model).ToListAsync();

            ViewBag.FromLocationId = new SelectList(locations, "Id", "Name", fromId);
            ViewBag.ToLocationId = new SelectList(locations, "Id", "Name", toId);
            ViewBag.CarId = new SelectList(cars, "Id", "PlateNumber", carId);
            var pricePerKm = await _context.AppSettings
                .Select(x => x.PricePerKm)
                .FirstOrDefaultAsync();

                if (pricePerKm == 0)
                {
                    pricePerKm = 100; // alapértelmezett Ft/km
                }
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> ExportXml(int id)
        {
            var ride = await _context.Rides
                .AsNoTracking()
                .Include(r => r.FromLocation)
                .Include(r => r.ToLocation)
                .Include(r => r.Car)
                .Include(r => r.Reservations)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (ride == null) return NotFound();

            var totalBookedSeats = ride.Reservations.Sum(x => x.Seats);
            var freeSeats = (ride.Car?.SeatsTotal ?? 0) - totalBookedSeats;

            var doc = new XDocument(
                new XDeclaration("1.0", "utf-8", "yes"),
                new XElement("Ride",
                    new XAttribute("id", ride.Id),

                    new XElement("Route",
                        new XElement("From", ride.FromLocation?.Name ?? ""),
                        new XElement("To", ride.ToLocation?.Name ?? "")
                    ),

                    new XElement("DepartureTime", ride.DepartureTime.ToString("yyyy-MM-dd HH:mm")),
                    new XElement("DistanceKm", ride.DistanceKm),

                    new XElement("Car",
                        new XElement("PlateNumber", ride.Car?.PlateNumber ?? ""),
                        new XElement("Brand", ride.Car?.Brand ?? ""),
                        new XElement("Model", ride.Car?.Model ?? ""),
                        new XElement("SeatsTotal", ride.Car?.SeatsTotal ?? 0)
                    ),

                    new XElement("Seats",
                        new XElement("Booked", totalBookedSeats),
                        new XElement("Free", freeSeats)
                    ),

                    new XElement("Passengers",
                        ride.Reservations.Select(res =>
                            new XElement("Passenger",
                                new XAttribute("reservationId", res.Id),
                                new XElement("Name", res.Name ?? ""),
                                new XElement("Email", res.Email ?? ""),
                                new XElement("Phone", res.Phone ?? ""),
                                new XElement("Seats", res.Seats),
                                new XElement("CreatedAt", res.CreatedAt.ToString("yyyy-MM-dd HH:mm"))
                            )
                        )
                    )
                )
            );

            return File(Encoding.UTF8.GetBytes(doc.ToString()), "application/xml", $"ride_{ride.Id}.xml");
        }

    }
}
