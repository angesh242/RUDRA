using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using RUDRA.Core.Models;
using RUDRA.Models;
using RUDRA.Models.DBContext;

namespace RUDRA.Rudra.Web.Controllers
{
    public class CountryController : Controller
    {
        private ApplicationDBContext _context;

        public CountryController(ApplicationDBContext dbContext)
        {
            _context = dbContext;
        }
        public IActionResult Index()
        {
            var data = _context.Country.ToList();
            return View(data);
        }
        public IActionResult Create()
        {
            return View();
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Create(Country country)
        {
            if (ModelState.IsValid)
            {
                _context.Country.Add(country);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(country);
        }

        public IActionResult Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var country = _context.Country.FirstOrDefault(a => a.cid == id);
            if (country == null)
                return NotFound();

            return View(country);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Country country)
        {
            
            if (id != country.cid)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Country.Update(country);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(country);
        }

        public IActionResult Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var country = _context.Country.FirstOrDefault(a => a.cid == id);
            if (country == null)
                return NotFound();

            return View(country);
        }

        // POST: Account/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var country = _context.Country.FirstOrDefault(a => a.cid == id);
            if (country != null)
            {
                _context.Country.Remove(country);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
