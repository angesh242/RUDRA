using Microsoft.AspNetCore.Mvc;
using RUDRA.Core.Models;
using RUDRA.Models;
using RUDRA.Models.DBContext;

namespace RUDRA.Rudra.Web.Controllers
{
    public class CityControllers : Controller
    {
        private readonly ApplicationDBContext _context;

        public CityControllers(ApplicationDBContext context)
        {
            _context = context;
        }

        // GET: Account
        public IActionResult Index()
        {
            var city = _context.Citie.ToList();
            return View(city);
        }

        // GET: Account/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
                return NotFound();

            var city = _context.Citie.FirstOrDefault(a => a.cityid == id);
            if (city == null)
                return NotFound();

            return View(city);
        }

        // GET: Account/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Account/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(City city)
        {
            if (ModelState.IsValid)
            {
                _context.Citie.Add(city);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(city);
        }

        // GET: Account/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var city = _context.Citie.FirstOrDefault(a => a.cityid == id);
            if (city == null)
                return NotFound();

            return View(city);
        }

        // POST: Account/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, City city)
        {
            if (id != city.cityid)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Citie.Update(city);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(city);
        }

        // GET: Account/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var city = _context.Citie.FirstOrDefault(a => a.cityid == id);
            if (city == null)
                return NotFound();

            return View(city);
        }

        // POST: Account/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var city = _context.Citie.FirstOrDefault(a => a.cityid == id);
            if (city != null)
            {
                _context.Citie.Remove(city);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
