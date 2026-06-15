using Microsoft.AspNetCore.Mvc;
using RUDRA.Core.Models;
using RUDRA.Models;
using RUDRA.Models.DBContext;

namespace RUDRA.Rudra.Web.Controllers
{
    public class AreaControllers : Controller
    {
        private readonly ApplicationDBContext _context;

        public AreaControllers(ApplicationDBContext context)
        {
            _context = context;
        }

        // GET: Account
        public IActionResult Index()
        {
            var areas = _context.Area.ToList();
            return View(areas);
        }

        // GET: Account/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
                return NotFound();

            var area = _context.Area.FirstOrDefault(a => a.area_id == id);
            if (area == null)
                return NotFound();

            return View(area);
        }

        // GET: Account/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Account/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Area area)
        {
            if (ModelState.IsValid)
            {
                _context.Area.Add(area);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(area);
        }

        // GET: Account/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var area = _context.Area.FirstOrDefault(a => a.area_id == id);
            if (area == null)
                return NotFound();

            return View(area);
        }

        // POST: Account/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Area area)
        {
            if (id != area.area_id)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Area.Update(area);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(area);
        }

        // GET: Account/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var area = _context.Area.FirstOrDefault(a => a.area_id == id);
            if (area == null)
                return NotFound();

            return View(area);
        }

        // POST: Account/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var area = _context.Area.FirstOrDefault(a => a.area_id == id);
            if (area != null)
            {
                _context.Area.Remove(area);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
