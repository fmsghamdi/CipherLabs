using System.Linq;
using System.Threading.Tasks;
using CL.ActiveEngine.Core.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Synk.Domain.Config;

namespace CL.ActiveEngine.Web.Controllers
{
    public class AdConnectionsController : Controller
    {
        private readonly SynkConfigDbContext _db;
        public AdConnectionsController(SynkConfigDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var items = await _db.AdConnections.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync();
            return View(items);
        }

        public IActionResult Create()
        {
            return View(new AdConnection { IsActive = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AdConnection model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.AdConnections.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var item = await _db.AdConnections.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AdConnection model)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return View(model);
            _db.Entry(model).State = EntityState.Modified;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.AdConnections.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _db.AdConnections.FindAsync(id);
            if (item == null) return NotFound();
            _db.AdConnections.Remove(item);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
