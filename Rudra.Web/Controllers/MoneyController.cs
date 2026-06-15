using Microsoft.AspNetCore.Mvc;
using RUDRA.Core.Models;
using RUDRA.Models;
using RUDRA.Models.DBContext;

namespace RUDRA.Rudra.Web.Controllers
{
    public class MoneyController : Controller
    {
        private readonly ApplicationDBContext _context;

        public MoneyController(ApplicationDBContext context)
        {
            _context = context;
        }

        // GET: Account
        public IActionResult Index()
        {
            var money = _context.Money.ToList();
            return View(money);
        }

        // GET: Account/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
                return NotFound();
            var money = _context.Money.FirstOrDefault(a => a.mid == id);
            if (money == null)
                return NotFound();

            return View(money);
        }

        // GET: Account/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Account/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Money money)
        {
            if (ModelState.IsValid)
            {
                _context.Money.Add(money);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(money);
        }

        // GET: Account/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var money = _context.Money.FirstOrDefault(a => a.mid == id);
            if (money == null)
                return NotFound();

            return View(money);
        }

        // POST: Account/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Money money)
        {
            if (id != money.mid)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Money.Update(money);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(money);
        }

        // GET: Account/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var money = _context.Money.FirstOrDefault(a => a.mid == id);
            if (money == null)
                return NotFound();

            return View(money);
        }

        // POST: Account/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var money = _context.Money.FirstOrDefault(a => a.mid == id);
            if (money != null)
            {
                _context.Money.Remove(money);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
