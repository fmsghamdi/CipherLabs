using System.Linq;
using System.Threading.Tasks;
using CL.ActiveEngine.Core.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Synk.Domain.Config;

namespace CL.ActiveEngine.Web.Controllers
{
    public class OuMappingsController : Controller
    {
        private readonly SynkConfigDbContext _db;
        public OuMappingsController(SynkConfigDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var items = await _db.OuMappings.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync();
            return View(items);
        }

        public IActionResult Create()
        {
            return View(new OuMapping { IsEnabled = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OuMapping model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.OuMappings.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var item = await _db.OuMappings.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, OuMapping model)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return View(model);
            _db.Entry(model).State = EntityState.Modified;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.OuMappings.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _db.OuMappings.FindAsync(id);
            if (item == null) return NotFound();
            _db.OuMappings.Remove(item);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
