using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using telekocsi_bead.Data;
using telekocsi_bead.Models;

namespace telekocsi_bead.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AppSettingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AppSettingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Edit()
        {
            var setting = await _context.AppSettings.FirstOrDefaultAsync();
            if (setting == null)
            {
                setting = new AppSetting { PricePerKm = 100};
                _context.AppSettings.Add(setting);
                await _context.SaveChangesAsync();
            }
            return View(setting);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AppSetting model)
        {
            var setting = await _context.AppSettings.FirstOrDefaultAsync();

            if (setting == null)
            {
                setting = new AppSetting { PricePerKm = model.PricePerKm };
                _context.AppSettings.Add(setting);
            }
            else if(setting != null)
            {
                model.PricePerKm = setting.PricePerKm;
            }


            await _context.SaveChangesAsync();
            TempData["Success"] = "Ár sikeresen frissítve";
            return RedirectToAction(nameof(Edit));
        }



    }
}
