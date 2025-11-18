using System.Linq;
using System.Threading.Tasks;
using CL.ActiveEngine.Core.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CL.ActiveEngine.Web.Controllers
{
    public class SyncJobsController : Controller
    {
        private readonly SynkConfigDbContext _configDb;
        public SyncJobsController(SynkConfigDbContext configDb)
        {
            _configDb = configDb;
        }

        // GET: /SyncJobs
        public async Task<IActionResult> Index()
        {
            var jobs = await _configDb.SyncJobs
                .AsNoTracking()
                .OrderByDescending(j => j.Id)
                .Take(200)
                .ToListAsync();
            return View(jobs);
        }

        // GET: /SyncJobs/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var job = await _configDb.SyncJobs.AsNoTracking().FirstOrDefaultAsync(j => j.Id == id);
            if (job == null) return NotFound();
            ViewBag.Job = job;
            var details = await _configDb.SyncJobDetails
                .AsNoTracking()
                .Where(d => d.SyncJobId == id)
                .OrderBy(d => d.Id)
                .ToListAsync();
            return View(details);
        }
    }
}
